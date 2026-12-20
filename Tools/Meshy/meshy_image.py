#!/usr/bin/env python3
"""Generate images with the Meshy Image to Image API (v2). Standard library only.

The key is read from the MESHY_API_KEY environment variable. Each job costs credits
(nano-banana-pro: 9). Jobs run in parallel; a failed job does not stop the others.

Usage: python Tools/Meshy/meshy_image.py jobs.json
jobs.json: [{"out": "a.png", "prompt": "...", "refs": ["x.png"], "aspect": "1:1", "model": "nano-banana-pro"}]
Jobs whose "out" file already exists are skipped, so a rerun only pays for what is missing.
"""
import base64
import json
import mimetypes
import os
import sys
import time
import urllib.error
import urllib.request
from concurrent.futures import ThreadPoolExecutor

API = "https://api.meshy.ai/openapi/v2"
DEFAULT_MODEL = "nano-banana-pro"
POLL_SECONDS = 4
TIMEOUT_SECONDS = 540
MAX_PARALLEL = 5


def call(method, path, body=None):
    headers = {
        "Authorization": "Bearer " + os.environ["MESHY_API_KEY"],
        "Content-Type": "application/json",
        "User-Agent": "image-tool/1.0",
    }
    data = json.dumps(body).encode() if body is not None else None
    for attempt in range(6):
        request = urllib.request.Request(API + path, data=data, headers=headers, method=method)
        try:
            with urllib.request.urlopen(request, timeout=90) as response:
                return json.load(response)
        except urllib.error.HTTPError as error:
            text = error.read().decode("utf8", "replace")[:400]
            if error.code == 429 and attempt < 5:  # rejected, so nothing was charged
                time.sleep(5 * (attempt + 1))
                continue
            raise RuntimeError(f"HTTP {error.code}: {text}")


def data_uri(path):
    mime = mimetypes.guess_type(path)[0] or "image/png"
    with open(path, "rb") as file:
        return f"data:{mime};base64," + base64.b64encode(file.read()).decode()


def run(job):
    out = job["out"]
    if os.path.exists(out):
        return f"SKIP {out}"
    try:
        task = call("POST", "/image-to-image", {
            "ai_model": job.get("model", DEFAULT_MODEL),
            "prompt": job["prompt"],
            "reference_image_urls": [data_uri(ref) for ref in job["refs"]],
            "aspect_ratio": job.get("aspect", "1:1"),
            # The API default is "transparent", which erases scenery and eats dark outlines.
            "background": job.get("background", "opaque"),
        })
        task_id = task["id"]
        print(f"START {out} task={task_id}", flush=True)
        deadline = time.time() + TIMEOUT_SECONDS
        while task["status"] in ("PENDING", "IN_PROGRESS"):
            if time.time() > deadline:
                return f"TIMEOUT {out} task={task_id}"
            time.sleep(POLL_SECONDS)
            task = call("GET", f"/tasks/{task_id}")
        if task["status"] != "SUCCEEDED":
            return f"FAILED {out} task={task_id} {task.get('task_error')}"
        with urllib.request.urlopen(task["output"]["image_urls"][0], timeout=120) as response:
            content = response.read()
        os.makedirs(os.path.dirname(os.path.abspath(out)), exist_ok=True)
        with open(out, "wb") as file:
            file.write(content)
        return f"OK {out} credits={task.get('consumed_credits')}"
    except Exception as error:
        return f"ERROR {out} {error}"


def main():
    with open(sys.argv[1], encoding="utf8") as file:
        jobs = json.load(file)
    failed = False
    with ThreadPoolExecutor(MAX_PARALLEL) as pool:
        for result in pool.map(run, jobs):
            print(result, flush=True)
            failed |= not result.startswith(("OK", "SKIP"))
    sys.exit(1 if failed else 0)


if __name__ == "__main__":
    main()
