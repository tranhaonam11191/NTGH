#!/usr/bin/env bash
# Run one agy task while watching the account quota.
# When any Gemini limit reaches 98% used (2% remaining), stop the task,
# note it in docs/AgyPending/PENDING.md and exit 98 so the caller can
# schedule a resume (3:21 AM).
#
# Usage: Tools/Agy/agy_guard.sh <log_file> <task_name> -- <agy args...>
# Example:
#   Tools/Agy/agy_guard.sh /path/agy_A2.log A2 -- -p "..." --add-dir "D:\NTGH" --dangerously-skip-permissions

set -u
LOG="$1"; TASK="$2"; shift 2
[ "${1:-}" = "--" ] && shift

THRESHOLD_USED=${AGY_GUARD_THRESHOLD:-98}
POLL_SECONDS=${AGY_GUARD_POLL:-90}
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
PENDING="$ROOT/docs/AgyPending/PENDING.md"

# Prints the highest "used" percent across Gemini limits, or nothing if unknown.
max_used() {
    timeout 60 agy usage 2>/dev/null | awk -F'\t' '
        /Gemini/ { gsub(/%/, "", $3); if ($3 != "") { used = 100 - $3; if (used > m) m = used } }
        END { if (m != "") print m }'
}

before=$(max_used)
if [ -n "$before" ] && [ "$before" -ge "$THRESHOLD_USED" ]; then
    echo "[agy_guard] quota already at ${before}% used, task $TASK not started" | tee -a "$LOG"
    exit 98
fi

agy "$@" >> "$LOG" 2>&1 &
PID=$!
echo "[agy_guard] task $TASK started (pid $PID), quota ${before:-?}% used" >> "$LOG"

while kill -0 "$PID" 2>/dev/null; do
    sleep "$POLL_SECONDS"
    kill -0 "$PID" 2>/dev/null || break
    used=$(max_used)
    if [ -n "$used" ] && [ "$used" -ge "$THRESHOLD_USED" ]; then
        winpid=$(cat "/proc/$PID/winpid" 2>/dev/null)
        if [ -n "$winpid" ]; then taskkill //PID "$winpid" //T //F > /dev/null 2>&1; fi
        kill "$PID" 2>/dev/null
        msg="| $(date +%Y-%m-%d) | $TASK (agy_guard) | stopped at ${used}% quota used | log: $LOG | Dừng theo quy tắc 98%; hẹn chạy lại 3:21 sáng. |"
        echo "$msg" >> "$PENDING"
        echo "[agy_guard] STOPPED: quota ${used}% used" >> "$LOG"
        exit 98
    fi
done

wait "$PID"
code=$?
echo "[agy_guard] task $TASK finished with code $code" >> "$LOG"
exit $code
