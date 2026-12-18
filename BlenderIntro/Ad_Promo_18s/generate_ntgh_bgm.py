import math
import os
import random
import struct
import wave

SR = 44100
INTRO_WAV = r"D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Scenes\Main\NTGH_Intro_16bit_5s.wav"
OUT_GAME_DIR = r"D:\Projects_UNITY\NTGH2\ntgh\Assets\Project\Audio"
OUT_AD_DIR = r"D:\Projects_UNITY\NTGH2\ntgh\BlenderIntro\Ad_Promo_18s\assets"
os.makedirs(OUT_GAME_DIR, exist_ok=True)
os.makedirs(OUT_AD_DIR, exist_ok=True)

GAME_BGM_OUT = os.path.join(OUT_GAME_DIR, "NTGH_BGM_HuongCang_Loop.wav")
AD_BGM_OUT = os.path.join(OUT_AD_DIR, "NTGH_Ad_BGM_18s.wav")

# Note frequencies (D minor / D minor pentatonic - matches NTGH_Intro_16bit_5s.wav)
NOTES = {
    "D2": 73.42, "F2": 87.31, "G2": 98.00, "A2": 110.00, "Bb2": 116.54, "C3": 130.81,
    "D3": 146.83, "E3": 164.81, "F3": 174.61, "G3": 196.00, "A3": 220.00, "Bb3": 233.08, "C4": 261.63,
    "D4": 293.66, "E4": 329.63, "F4": 349.23, "G4": 392.00, "A4": 440.00, "Bb4": 466.16, "C5": 523.25,
    "D5": 587.33, "E5": 659.25, "F5": 698.46, "G5": 783.99, "A5": 880.00, "Bb5": 932.33, "C6": 1046.50,
    "D6": 1174.66,
}


def clamp(x):
    return -1.0 if x < -1.0 else (1.0 if x > 1.0 else x)


def load_intro_stereo():
    with wave.open(INTRO_WAV, "rb") as w:
        ch, sr, nf = w.getnchannels(), w.getframerate(), w.getnframes()
        raw = w.readframes(nf)
    data = struct.unpack("<" + "h" * (nf * ch), raw)
    left = [0.0] * nf
    right = [0.0] * nf
    if ch == 2:
        for i in range(nf):
            left[i] = data[2 * i] / 32768.0
            right[i] = data[2 * i + 1] / 32768.0
    else:
        for i in range(nf):
            v = data[i] / 32768.0
            left[i] = v
            right[i] = v
    return left, right


def save_stereo(path, left, right):
    nf = len(left)
    peak = max(max(abs(x) for x in left), max(abs(x) for x in right), 1e-6)
    gain = min(0.88 / peak, 1.0)
    buf = bytearray(nf * 4)
    for i in range(nf):
        l = int(clamp(left[i] * gain) * 32767.0)
        r = int(clamp(right[i] * gain) * 32767.0)
        struct.pack_into("<hh", buf, i * 4, l, r)
    with wave.open(path, "wb") as w:
        w.setnchannels(2)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(buf)
    print(f"Saved: {path} ({nf / SR:.2f}s, peak_norm={peak * gain:.2f})")


def add_kick(L, R, t0, vol=0.55):
    start = int(t0 * SR)
    dur = int(0.18 * SR)
    end = min(len(L), start + dur)
    phase = 0.0
    for i in range(start, end):
        t = (i - start) / SR
        freq = 155.0 * math.exp(-t * 24.0) + 46.0
        phase += 2.0 * math.pi * freq / SR
        env = math.exp(-t * 16.0)
        s = math.sin(phase) * env * vol
        # Slight click punch
        if t < 0.008:
            s += math.sin(2.0 * math.pi * 800.0 * t) * (1.0 - t / 0.008) * 0.22 * vol
        L[i] += s
        R[i] += s


def add_snare(L, R, t0, vol=0.28, rng=None):
    start = int(t0 * SR)
    dur = int(0.14 * SR)
    end = min(len(L), start + dur)
    for i in range(start, end):
        t = (i - start) / SR
        env = math.exp(-t * 22.0)
        noise = (rng.random() * 2.0 - 1.0) if rng else 0.0
        body = math.sin(2.0 * math.pi * 195.0 * t) * math.exp(-t * 32.0) * 0.45
        s = (noise * 0.72 + body) * env * vol
        L[i] += s * 0.96
        R[i] += s * 1.04


def add_hat(L, R, t0, vol=0.10, open_hat=False, rng=None):
    start = int(t0 * SR)
    dur = int((0.14 if open_hat else 0.04) * SR)
    end = min(len(L), start + dur)
    decay = 18.0 if open_hat else 75.0
    prev = 0.0
    for i in range(start, end):
        t = (i - start) / SR
        env = math.exp(-t * decay)
        n = (rng.random() * 2.0 - 1.0) if rng else 0.0
        hp = n - prev  # Quick high-pass for metallic crisp hat
        prev = n
        s = hp * env * vol
        L[i] += s * 1.05
        R[i] += s * 0.88


def add_bass(L, R, t0, dur_s, freq, vol=0.26):
    start = int(t0 * SR)
    dur = int(dur_s * SR)
    end = min(len(L), start + dur)
    for i in range(start, end):
        t = (i - start) / SR
        env = min(1.0, t / 0.008) * math.exp(-t * 3.8)
        # Retro FM / punchy saw-sub bass
        sub = math.sin(2.0 * math.pi * freq * t)
        saw = 0.0
        for h in (1, 2, 3, 4):
            saw += math.sin(2.0 * math.pi * freq * h * t) / (h * h)
        s = (0.68 * sub + 0.42 * saw) * env * vol
        L[i] += s
        R[i] += s


def add_lead(L, R, t0, dur_s, freq, vol=0.16, pan=0.0, vib=True):
    start = int(t0 * SR)
    dur = int(dur_s * SR)
    end = min(len(L), start + dur)
    gl = vol * (1.0 - max(0.0, pan))
    gr = vol * (1.0 + min(0.0, pan))
    phase = 0.0
    for i in range(start, end):
        t = (i - start) / SR
        att = min(1.0, t / 0.015)
        rel = 1.0 if t < dur_s * 0.72 else max(0.0, 1.0 - (t - dur_s * 0.72) / (dur_s * 0.28 + 1e-4))
        env = att * rel
        vibrato = (1.0 + 0.007 * math.sin(2.0 * math.pi * 5.8 * t)) if (vib and t > 0.08) else 1.0
        f = freq * vibrato
        phase += 2.0 * math.pi * f / SR
        # 16-bit East-Asian bowed synth (erhu-ish square+triangle blend)
        tri = 2.0 * abs(2.0 * ((phase / (2.0 * math.pi)) % 1.0) - 1.0) - 1.0
        sq = 0.55 if math.sin(phase) >= 0 else -0.55
        s = (0.58 * tri + 0.42 * sq) * env
        L[i] += s * gl
        R[i] += s * gr


def add_pad(L, R, t0, dur_s, freqs, vol=0.075):
    start = int(t0 * SR)
    dur = int(dur_s * SR)
    end = min(len(L), start + dur)
    for i in range(start, end):
        t = (i - start) / SR
        att = min(1.0, t / 0.14)
        rel = 1.0 if t < dur_s * 0.75 else max(0.0, 1.0 - (t - dur_s * 0.75) / (dur_s * 0.25 + 1e-4))
        env = att * rel * vol
        sl = 0.0
        sr = 0.0
        for idx, f in enumerate(freqs):
            sl += math.sin(2.0 * math.pi * (f * 0.997) * t + idx)
            sr += math.sin(2.0 * math.pi * (f * 1.003) * t + idx)
        L[i] += sl * env * 0.5
        R[i] += sr * env * 0.5


def render_section(L, R, start_bar, num_bars, bpm, intensity, rng):
    beat = 60.0 / bpm
    bar = beat * 4.0
    chords = [
        ("D2", ["D3", "F3", "A3"]),
        ("Bb2", ["Bb2", "D3", "F3"]),
        ("C3", ["C3", "E3", "G3"]),
        ("A2", ["A2", "C4", "E4"]),
    ]
    # Iconic Hương Cảng triad pentatonic melody motifs (matching intro Dm/F/A/D peaks)
    mel_a = [
        (0.0, 0.75, "D5"), (0.75, 0.25, "F5"), (1.0, 0.5, "A5"), (1.5, 0.5, "G5"),
        (2.0, 1.0, "F5"), (3.0, 0.5, "D5"), (3.5, 0.5, "C5"),
        (4.0, 1.0, "Bb4"), (5.0, 0.5, "D5"), (5.5, 0.5, "F5"),
        (6.0, 1.5, "G5"), (7.5, 0.5, "A5"),
        (8.0, 0.75, "A5"), (8.75, 0.25, "G5"), (9.0, 0.5, "F5"), (9.5, 0.5, "E5"),
        (10.0, 1.0, "C5"), (11.0, 0.5, "E5"), (11.5, 0.5, "G5"),
        (12.0, 1.25, "A5"), (13.25, 0.75, "F5"), (14.0, 1.5, "D5"),
    ]
    mel_b = [
        (0.0, 0.5, "D6"), (0.5, 0.5, "C6"), (1.0, 0.5, "A5"), (1.5, 0.5, "F5"),
        (2.0, 0.75, "G5"), (2.75, 0.25, "A5"), (3.0, 1.0, "D5"),
        (4.0, 0.5, "Bb5"), (4.5, 0.5, "A5"), (5.0, 0.5, "G5"), (5.5, 0.5, "F5"),
        (6.0, 1.0, "G5"), (7.0, 0.5, "A5"), (7.5, 0.5, "C6"),
        (8.0, 0.5, "D6"), (8.5, 0.5, "A5"), (9.0, 0.5, "F5"), (9.5, 0.5, "E5"),
        (10.0, 1.0, "G5"), (11.0, 1.0, "C6"),
        (12.0, 2.0, "A5"), (14.0, 1.5, "D5"),
    ]

    for b in range(num_bars):
        t_bar = (start_bar + b) * bar
        root, pad_ns = chords[b % 4]
        add_pad(L, R, t_bar, bar, [NOTES[n] for n in pad_ns], vol=0.068 + 0.02 * intensity)

        # Driving 8th-note retro bassline
        for step in range(8):
            ts = t_bar + step * beat * 0.5
            bv = (0.27 if step % 2 == 0 else 0.19) * (0.75 + 0.35 * intensity)
            freq = NOTES[root] * (2.0 if step in (3, 7) and intensity >= 1 else 1.0)
            add_bass(L, R, ts, beat * 0.45, freq, vol=bv)

        # Retro 16-bit drum groove
        if intensity >= 1:
            for k in (0.0, 1.5, 2.0, 3.0):
                add_kick(L, R, t_bar + k * beat, vol=0.52 if k in (0.0, 2.0) else 0.42)
            for sn in (1.0, 3.0):
                add_snare(L, R, t_bar + sn * beat, vol=0.28, rng=rng)
            for h in range(8):
                add_hat(L, R, t_bar + h * beat * 0.5, vol=0.095, open_hat=(h == 6), rng=rng)
        else:
            add_kick(L, R, t_bar, vol=0.38)
            add_kick(L, R, t_bar + 2.0 * beat, vol=0.32)
            add_hat(L, R, t_bar + 1.0 * beat, vol=0.06, rng=rng)
            add_hat(L, R, t_bar + 3.0 * beat, vol=0.06, rng=rng)

        # Arp sparkle during high intensity
        if intensity >= 2:
            arp = pad_ns + [pad_ns[1]]
            for step in range(8):
                na = arp[step % len(arp)]
                add_lead(L, R, t_bar + step * beat * 0.5, beat * 0.28, NOTES[na] * 2.0, vol=0.055, pan=(-0.4 if step % 2 == 0 else 0.4), vib=False)

    # Overlay melody
    for block_i in range(0, num_bars, 4):
        mot = mel_b if ((block_i // 4) % 2 == 1 or intensity >= 2) else mel_a
        t0 = (start_bar + block_i) * bar
        for offset_b, dur_b, nm in mot:
            if block_i + offset_b / 4.0 < num_bars:
                add_lead(L, R, t0 + offset_b * beat, dur_b * beat, NOTES[nm], vol=0.14 + 0.03 * intensity, pan=0.10 if (offset_b % 2 == 0) else -0.10)


def apply_simple_delay(L, R, delay_s=0.1875, fb=0.26, mix=0.20):
    d = int(delay_s * SR)
    n = len(L)
    outL = L[:]
    outR = R[:]
    for i in range(d, n):
        # Ping-pong stereo echo
        outL[i] += outR[i - d] * fb * mix + L[i - d] * mix * 0.35
        outR[i] += outL[i - d] * fb * mix + R[i - d] * mix * 0.35
    return outL, outR


def main():
    rng = random.Random(2026)
    bpm = 120.0

    # 1. 32-second seamless loopable Game BGM (16 bars @ 120 BPM)
    n_game = int(32.0 * SR)
    gL = [0.0] * n_game
    gR = [0.0] * n_game
    render_section(gL, gR, 0, 4, bpm, intensity=0, rng=rng)   # Atmospheric tension
    render_section(gL, gR, 4, 4, bpm, intensity=1, rng=rng)   # Groove drop
    render_section(gL, gR, 8, 4, bpm, intensity=2, rng=rng)   # Climax / Combat peak
    render_section(gL, gR, 12, 4, bpm, intensity=1, rng=rng)  # Smooth turnaround to loop!
    gL, gR = apply_simple_delay(gL, gR, delay_s=0.25, fb=0.24, mix=0.18)
    save_stereo(GAME_BGM_OUT, gL, gR)

    # 2. 18-second Promo Ad BGM (blends real NTGH_Intro_16bit_5s.wav into the extended beat!)
    n_ad = int(18.0 * SR)
    aL = [0.0] * n_ad
    aR = [0.0] * n_ad
    render_section(aL, aR, 0, 9, bpm, intensity=2, rng=rng)
    aL, aR = apply_simple_delay(aL, aR, delay_s=0.25, fb=0.24, mix=0.18)

    # Blend the real 5s intro riff at 0.0-5.0s with smooth crossfade into the extended drop!
    inL, inR = load_intro_stereo()
    for i in range(min(len(inL), n_ad)):
        t = i / SR
        w_in = 0.85 if t < 3.6 else max(0.0, 0.85 * (1.0 - (t - 3.6) / 1.4))
        w_bg = 0.25 if t < 2.2 else min(1.0, 0.25 + 0.75 * (t - 2.2) / 1.4)
        aL[i] = inL[i] * w_in + aL[i] * w_bg
        aR[i] = inR[i] * w_in + aR[i] * w_bg

    # Crisp end fade (last 1.1s)
    fade_start = int(16.9 * SR)
    for i in range(fade_start, n_ad):
        k = max(0.0, 1.0 - (i - fade_start) / (n_ad - fade_start))
        aL[i] *= k
        aR[i] *= k

    save_stereo(AD_BGM_OUT, aL, aR)


if __name__ == "__main__":
    main()
