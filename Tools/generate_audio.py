#!/usr/bin/env python3
"""Generate original Gemora audio assets.

All clips are synthesized from oscillators, envelopes and filtered noise.
No external samples, recordings or copyrighted melodies are used.
"""

from __future__ import annotations

import math
import os
import struct
import wave
from typing import Iterable, List, Sequence, Tuple

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), ".."))
SFX_DIR = os.path.join(ROOT, "Assets", "Audio", "SFX")
MUSIC_DIR = os.path.join(ROOT, "Assets", "Audio", "Music")
SFX_RATE = 22050
MUSIC_RATE = 44100
TAU = math.tau


def clamp(value: float, lo: float = -1.0, hi: float = 1.0) -> float:
    return lo if value < lo else hi if value > hi else value


def lerp(a: float, b: float, t: float) -> float:
    return a + (b - a) * t


def midi(note: float) -> float:
    return 440.0 * (2.0 ** ((note - 69.0) / 12.0))


def write_wav(path: str, samples: Sequence[float], sample_rate: int, channels: int = 1) -> None:
    os.makedirs(os.path.dirname(path), exist_ok=True)
    peak = max((abs(s) for s in samples), default=0.0)
    gain = 0.89 / peak if peak > 0.89 else 1.0
    frames = bytearray()
    if channels == 1:
        for sample in samples:
            frames += struct.pack("<h", int(clamp(sample * gain) * 32767.0))
    else:
        for i in range(0, len(samples), 2):
            frames += struct.pack("<hh", int(clamp(samples[i] * gain) * 32767.0), int(clamp(samples[i + 1] * gain) * 32767.0))
    with wave.open(path, "wb") as handle:
        handle.setnchannels(channels)
        handle.setsampwidth(2)
        handle.setframerate(sample_rate)
        handle.writeframes(frames)


def envelope(t: float, duration: float, attack: float, release: float) -> float:
    if t < 0.0 or t > duration:
        return 0.0
    if t < attack:
        return t / max(attack, 1e-6)
    remaining = duration - t
    if remaining < release:
        return max(0.0, remaining / max(release, 1e-6))
    return 1.0


def exp_decay(t: float, decay: float) -> float:
    return math.exp(-t / max(decay, 1e-6))


class Noise:
    def __init__(self, seed: int) -> None:
        self.state = seed & 0xFFFFFFFF

    def next(self) -> float:
        self.state = (1664525 * self.state + 1013904223) & 0xFFFFFFFF
        return (self.state / 2147483648.0) - 1.0


def sine(phase: float) -> float:
    return math.sin(phase)


def triangle(phase: float) -> float:
    x = (phase / TAU) % 1.0
    return 1.0 - 4.0 * abs(x - 0.5)


def add_tone(
    buffer: List[float],
    sample_rate: int,
    start: float,
    duration: float,
    freq: float,
    amp: float,
    attack: float,
    decay: float,
    harmonic: float = 0.0,
    detune: float = 0.0,
) -> None:
    start_i = int(start * sample_rate)
    count = int(duration * sample_rate)
    phase = 0.0
    phase2 = 0.0
    step = TAU * freq / sample_rate
    step2 = TAU * (freq * (1.0 + detune)) / sample_rate
    for i in range(count):
        idx = start_i + i
        if idx < 0 or idx >= len(buffer):
            continue
        t = i / sample_rate
        env = envelope(t, duration, attack, min(decay, duration * 0.85)) * exp_decay(t, decay)
        value = sine(phase) + harmonic * sine(phase * 2.0) + 0.18 * triangle(phase2)
        buffer[idx] += value * amp * env
        phase += step
        phase2 += step2


def add_pluck(buffer: List[float], sample_rate: int, start: float, freq: float, amp: float, duration: float = 0.55) -> None:
    start_i = int(start * sample_rate)
    count = int(duration * sample_rate)
    phase = 0.0
    step = TAU * freq / sample_rate
    for i in range(count):
        idx = start_i + i
        if idx < 0 or idx >= len(buffer):
            continue
        t = i / sample_rate
        env = (1.0 - math.exp(-t * 90.0)) * exp_decay(t, duration * 0.28)
        value = sine(phase) + 0.22 * sine(phase * 2.0) + 0.08 * sine(phase * 3.01)
        buffer[idx] += value * amp * env
        phase += step * (1.0 - 0.012 * t)


def add_soft_pluck(buffer: List[float], sample_rate: int, start: float, freq: float, amp: float, duration: float = 0.28) -> None:
    start_i = int(start * sample_rate)
    count = int(duration * sample_rate)
    phase = 0.0
    step = TAU * freq / sample_rate
    for i in range(count):
        idx = start_i + i
        if idx < 0 or idx >= len(buffer):
            continue
        t = i / sample_rate
        env = (1.0 - math.exp(-t * 26.0)) * exp_decay(t, duration * 0.46)
        value = sine(phase) + 0.08 * sine(phase * 2.0)
        buffer[idx] += value * amp * env
        phase += step


def add_bell(buffer: List[float], sample_rate: int, start: float, freq: float, amp: float, duration: float = 1.8) -> None:
    partials = ((1.0, 1.0), (2.01, 0.42), (2.74, 0.22), (4.07, 0.12), (5.43, 0.07))
    start_i = int(start * sample_rate)
    count = int(duration * sample_rate)
    phases = [0.0] * len(partials)
    for i in range(count):
        idx = start_i + i
        if idx < 0 or idx >= len(buffer):
            continue
        t = i / sample_rate
        env = (1.0 - math.exp(-t * 70.0)) * exp_decay(t, duration * 0.38)
        value = 0.0
        for p, (ratio, weight) in enumerate(partials):
            value += sine(phases[p]) * weight
            phases[p] += TAU * freq * ratio / sample_rate
        buffer[idx] += value * amp * env


def add_noise_burst(
    buffer: List[float],
    sample_rate: int,
    start: float,
    duration: float,
    amp: float,
    seed: int,
    lowpass: float,
    attack: float = 0.004,
) -> None:
    noise = Noise(seed)
    start_i = int(start * sample_rate)
    count = int(duration * sample_rate)
    filtered = 0.0
    alpha = clamp(lowpass, 0.02, 0.95)
    for i in range(count):
        idx = start_i + i
        if idx < 0 or idx >= len(buffer):
            continue
        t = i / sample_rate
        filtered = filtered + alpha * (noise.next() - filtered)
        env = envelope(t, duration, attack, duration * 0.7) * exp_decay(t, duration * 0.35)
        buffer[idx] += filtered * amp * env


def add_sweep(
    buffer: List[float],
    sample_rate: int,
    start: float,
    duration: float,
    freq_start: float,
    freq_end: float,
    amp: float,
    attack: float = 0.01,
) -> None:
    start_i = int(start * sample_rate)
    count = int(duration * sample_rate)
    phase = 0.0
    for i in range(count):
        idx = start_i + i
        if idx < 0 or idx >= len(buffer):
            continue
        t = i / sample_rate
        frac = t / max(duration, 1e-6)
        freq = lerp(freq_start, freq_end, frac)
        env = envelope(t, duration, attack, duration * 0.55)
        buffer[idx] += sine(phase) * amp * env
        phase += TAU * freq / sample_rate


def silence(seconds: float, sample_rate: int) -> List[float]:
    return [0.0] * int(seconds * sample_rate)


def generate_sfx(only: Sequence[str] | None = None) -> None:
    clips = {
        "gem_select.wav": sfx_select,
        "gem_swap.wav": sfx_swap,
        "invalid_swap.wav": sfx_invalid,
        "gem_match.wav": sfx_match,
        "magic_rocket.wav": sfx_rocket,
        "arcane_bomb.wav": sfx_bomb,
        "royal_orb.wav": sfx_orb,
        "special_combo.wav": sfx_combo,
        "cascade.wav": sfx_cascade,
        "frozen_tile.wav": sfx_ice,
        "victory.wav": sfx_victory,
        "defeat.wav": sfx_defeat,
        "ui_click.wav": sfx_ui,
    }
    selected = set(only) if only else set(clips)
    for name, builder in clips.items():
        if name in selected:
            write_wav(os.path.join(SFX_DIR, name), builder(), SFX_RATE, 1)


def sfx_select() -> List[float]:
    buf = silence(0.24, SFX_RATE)
    add_soft_pluck(buf, SFX_RATE, 0.0, midi(69), 0.34, 0.24)
    add_soft_pluck(buf, SFX_RATE, 0.035, midi(76), 0.11, 0.20)
    return buf


def sfx_swap() -> List[float]:
    buf = silence(0.26, SFX_RATE)
    add_noise_burst(buf, SFX_RATE, 0.0, 0.24, 0.22, 17, 0.18, 0.02)
    add_sweep(buf, SFX_RATE, 0.0, 0.22, midi(67), midi(79), 0.16, 0.02)
    add_tone(buf, SFX_RATE, 0.04, 0.16, midi(84), 0.08, 0.01, 0.08)
    return buf


def sfx_invalid() -> List[float]:
    buf = silence(0.20, SFX_RATE)
    add_tone(buf, SFX_RATE, 0.0, 0.12, midi(57), 0.16, 0.006, 0.07)
    add_tone(buf, SFX_RATE, 0.05, 0.12, midi(53), 0.12, 0.006, 0.08)
    add_noise_burst(buf, SFX_RATE, 0.0, 0.08, 0.06, 29, 0.12)
    return buf


def sfx_match() -> List[float]:
    buf = silence(0.24, SFX_RATE)
    add_bell(buf, SFX_RATE, 0.0, midi(84), 0.30, 0.24)
    add_tone(buf, SFX_RATE, 0.0, 0.10, midi(96), 0.10, 0.002, 0.04)
    add_noise_burst(buf, SFX_RATE, 0.0, 0.06, 0.08, 41, 0.35)
    return buf


def sfx_rocket() -> List[float]:
    buf = silence(0.38, SFX_RATE)
    add_sweep(buf, SFX_RATE, 0.0, 0.32, midi(62), midi(86), 0.20, 0.015)
    add_noise_burst(buf, SFX_RATE, 0.0, 0.34, 0.18, 53, 0.22, 0.03)
    add_bell(buf, SFX_RATE, 0.08, midi(91), 0.12, 0.28)
    return buf


def sfx_bomb() -> List[float]:
    buf = silence(0.46, SFX_RATE)
    add_tone(buf, SFX_RATE, 0.0, 0.28, midi(40), 0.28, 0.004, 0.16, 0.2)
    add_noise_burst(buf, SFX_RATE, 0.0, 0.40, 0.22, 71, 0.14, 0.008)
    add_bell(buf, SFX_RATE, 0.03, midi(76), 0.10, 0.36)
    add_sweep(buf, SFX_RATE, 0.0, 0.22, midi(70), midi(52), 0.10)
    return buf


def sfx_orb() -> List[float]:
    buf = silence(0.50, SFX_RATE)
    notes = (84, 88, 91, 96, 100)
    for i, note in enumerate(notes):
        add_bell(buf, SFX_RATE, i * 0.045, midi(note), 0.16, 0.36)
    add_sweep(buf, SFX_RATE, 0.0, 0.28, midi(72), midi(91), 0.10, 0.02)
    return buf


def sfx_combo() -> List[float]:
    buf = silence(0.62, SFX_RATE)
    add_tone(buf, SFX_RATE, 0.0, 0.30, midi(43), 0.20, 0.006, 0.18)
    add_sweep(buf, SFX_RATE, 0.0, 0.36, midi(64), midi(88), 0.14, 0.02)
    add_noise_burst(buf, SFX_RATE, 0.0, 0.42, 0.16, 89, 0.16, 0.02)
    for i, note in enumerate((79, 84, 88, 91, 96)):
        add_bell(buf, SFX_RATE, 0.04 + i * 0.05, midi(note), 0.12, 0.40)
    return buf


def sfx_cascade() -> List[float]:
    buf = silence(0.34, SFX_RATE)
    add_soft_pluck(buf, SFX_RATE, 0.00, midi(64), 0.26, 0.24)
    add_soft_pluck(buf, SFX_RATE, 0.07, midi(67), 0.26, 0.24)
    add_soft_pluck(buf, SFX_RATE, 0.14, midi(71), 0.28, 0.22)
    return buf


def sfx_ice() -> List[float]:
    buf = silence(0.28, SFX_RATE)
    add_noise_burst(buf, SFX_RATE, 0.0, 0.16, 0.20, 101, 0.55, 0.002)
    add_tone(buf, SFX_RATE, 0.0, 0.10, midi(98), 0.10, 0.001, 0.04, 0.4)
    add_tone(buf, SFX_RATE, 0.03, 0.12, midi(93), 0.08, 0.001, 0.05, 0.3)
    add_bell(buf, SFX_RATE, 0.02, midi(101), 0.08, 0.18)
    return buf


def sfx_victory() -> List[float]:
    buf = silence(1.35, SFX_RATE)
    melody = ((0.00, 74), (0.16, 78), (0.32, 81), (0.50, 86), (0.78, 81), (0.96, 86))
    for start, note in melody:
        add_pluck(buf, SFX_RATE, start, midi(note), 0.22, 0.42)
        add_bell(buf, SFX_RATE, start, midi(note + 12), 0.08, 0.50)
    add_tone(buf, SFX_RATE, 0.0, 1.20, midi(50), 0.10, 0.04, 0.50)
    add_tone(buf, SFX_RATE, 0.0, 1.20, midi(57), 0.08, 0.05, 0.50)
    return buf


def sfx_defeat() -> List[float]:
    buf = silence(1.20, SFX_RATE)
    melody = ((0.00, 81), (0.22, 78), (0.44, 74), (0.70, 69))
    for start, note in melody:
        add_pluck(buf, SFX_RATE, start, midi(note), 0.18, 0.46)
    add_tone(buf, SFX_RATE, 0.0, 1.10, midi(45), 0.10, 0.05, 0.55)
    return buf


def sfx_ui() -> List[float]:
    buf = silence(0.09, SFX_RATE)
    add_tone(buf, SFX_RATE, 0.0, 0.07, midi(79), 0.18, 0.002, 0.03, 0.1)
    add_noise_burst(buf, SFX_RATE, 0.0, 0.03, 0.05, 7, 0.4)
    return buf


def generate_music() -> None:
    duration = 32.0
    fade = 1.5
    total = duration + fade
    sample_rate = MUSIC_RATE
    length = int(total * sample_rate)
    left = [0.0] * length
    right = [0.0] * length

    # Soft D-major pad with slow motion.
    pad_notes = (50, 57, 62, 66)
    for channel, buf in enumerate((left, right)):
        detune = 0.0015 if channel == 0 else -0.0012
        for note in pad_notes:
            add_pad(buf, sample_rate, 0.0, total, midi(note), 0.07, detune)

    # Harp-like arpeggio, original pattern in D major / B minor color.
    harp_pattern = (
        62, 66, 69, 74, 69, 66, 64, 69,
        62, 66, 71, 74, 71, 66, 64, 62,
        59, 62, 66, 71, 74, 71, 66, 62,
        57, 62, 66, 69, 74, 69, 66, 62,
    )
    step = 0.5
    t = 0.0
    index = 0
    while t < total:
        note = harp_pattern[index % len(harp_pattern)]
        pan = 0.35 if index % 2 == 0 else 0.65
        amp = 0.10 if index % 4 else 0.12
        add_gentle_harp_stereo(left, right, sample_rate, t, midi(note), amp, pan, 0.86)
        t += step
        index += 1

    # Soft piano chords in the same D-major / B-minor harmony. No bells.
    piano_chords = (
        (0.0, (50, 57, 62), 0.055),
        (8.0, (47, 54, 59), 0.050),
        (16.0, (50, 57, 66), 0.055),
        (24.0, (45, 52, 57), 0.050),
    )
    for start, chord, amp in piano_chords:
        for i, note in enumerate(chord):
            pan = 0.42 + 0.08 * i
            add_soft_piano_stereo(left, right, sample_rate, start + i * 0.04, midi(note), amp, pan, 3.4)

    # Crossfade the extra tail into the start for a seamless loop.
    loop_len = int(duration * sample_rate)
    fade_len = int(fade * sample_rate)
    out_l = left[:loop_len]
    out_r = right[:loop_len]
    for i in range(fade_len):
        w = i / fade_len
        src = loop_len + i
        out_l[i] = out_l[i] * w + left[src] * (1.0 - w)
        out_r[i] = out_r[i] * w + right[src] * (1.0 - w)

    # Match first and last samples to avoid a click at the loop point.
    out_l[-1] = out_l[0]
    out_r[-1] = out_r[0]

    peak = 0.0
    for i in range(loop_len):
        peak = max(peak, abs(out_l[i]), abs(out_r[i]))
    music_gain = 0.62 / peak if peak > 0.0 else 1.0
    interleaved: List[float] = []
    for i in range(loop_len):
        interleaved.append(out_l[i] * music_gain)
        interleaved.append(out_r[i] * music_gain)
    write_wav(os.path.join(MUSIC_DIR, "enchanted_kingdom_loop.wav"), interleaved, sample_rate, 2)


def add_pad(buffer: List[float], sample_rate: int, start: float, duration: float, freq: float, amp: float, detune: float) -> None:
    start_i = int(start * sample_rate)
    count = int(duration * sample_rate)
    phase = 0.0
    phase2 = 0.0
    step = TAU * freq / sample_rate
    step2 = TAU * freq * (1.0 + detune) / sample_rate
    for i in range(count):
        idx = start_i + i
        if idx < 0 or idx >= len(buffer):
            continue
        t = i / sample_rate
        lfo = 0.72 + 0.28 * math.sin(TAU * 0.07 * t + freq * 0.01)
        fade_in = min(1.0, t / 1.2)
        value = 0.62 * sine(phase) + 0.28 * triangle(phase2) + 0.10 * sine(phase * 2.0)
        buffer[idx] += value * amp * lfo * fade_in
        phase += step
        phase2 += step2


def add_gentle_harp(buffer: List[float], sample_rate: int, start: float, freq: float, amp: float, duration: float) -> None:
    start_i = int(start * sample_rate)
    count = int(duration * sample_rate)
    phase = 0.0
    step = TAU * freq / sample_rate
    for i in range(count):
        idx = start_i + i
        if idx < 0 or idx >= len(buffer):
            continue
        t = i / sample_rate
        env = (1.0 - math.exp(-t * 18.0)) * exp_decay(t, duration * 0.48)
        value = sine(phase) + 0.09 * sine(phase * 2.0)
        buffer[idx] += value * amp * env
        phase += step


def add_soft_piano(buffer: List[float], sample_rate: int, start: float, freq: float, amp: float, duration: float) -> None:
    start_i = int(start * sample_rate)
    count = int(duration * sample_rate)
    phase = 0.0
    step = TAU * freq / sample_rate
    for i in range(count):
        idx = start_i + i
        if idx < 0 or idx >= len(buffer):
            continue
        t = i / sample_rate
        env = (1.0 - math.exp(-t * 12.0)) * exp_decay(t, duration * 0.55)
        value = sine(phase) + 0.12 * sine(phase * 2.0) + 0.03 * sine(phase * 3.0)
        buffer[idx] += value * amp * env
        phase += step


def add_stereo_voice(
    left: List[float],
    right: List[float],
    sample_rate: int,
    start: float,
    freq: float,
    amp: float,
    pan: float,
    duration: float,
    renderer,
) -> None:
    tmp = [0.0] * (int(start * sample_rate) + int(duration * sample_rate) + 2)
    renderer(tmp, sample_rate, start, freq, amp, duration)
    gain_l = math.cos(pan * math.pi * 0.5)
    gain_r = math.sin(pan * math.pi * 0.5)
    for i, sample in enumerate(tmp):
        if i >= len(left):
            break
        left[i] += sample * gain_l
        right[i] += sample * gain_r


def add_gentle_harp_stereo(
    left: List[float],
    right: List[float],
    sample_rate: int,
    start: float,
    freq: float,
    amp: float,
    pan: float,
    duration: float,
) -> None:
    add_stereo_voice(left, right, sample_rate, start, freq, amp, pan, duration, add_gentle_harp)


def add_soft_piano_stereo(
    left: List[float],
    right: List[float],
    sample_rate: int,
    start: float,
    freq: float,
    amp: float,
    pan: float,
    duration: float,
) -> None:
    add_stereo_voice(left, right, sample_rate, start, freq, amp, pan, duration, add_soft_piano)


def add_pluck_stereo(
    left: List[float],
    right: List[float],
    sample_rate: int,
    start: float,
    freq: float,
    amp: float,
    pan: float,
    duration: float,
) -> None:
    tmp = [0.0] * (int(start * sample_rate) + int(duration * sample_rate) + 2)
    add_pluck(tmp, sample_rate, start, freq, amp, duration)
    gain_l = math.cos(pan * math.pi * 0.5)
    gain_r = math.sin(pan * math.pi * 0.5)
    for i, sample in enumerate(tmp):
        if i >= len(left):
            break
        left[i] += sample * gain_l
        right[i] += sample * gain_r


def add_bell_stereo(
    left: List[float],
    right: List[float],
    sample_rate: int,
    start: float,
    freq: float,
    amp: float,
    pan: float,
    duration: float,
) -> None:
    tmp = [0.0] * (int(start * sample_rate) + int(duration * sample_rate) + 2)
    add_bell(tmp, sample_rate, start, freq, amp, duration)
    gain_l = math.cos(pan * math.pi * 0.5)
    gain_r = math.sin(pan * math.pi * 0.5)
    for i, sample in enumerate(tmp):
        if i >= len(left):
            break
        left[i] += sample * gain_l
        right[i] += sample * gain_r


def main() -> None:
    import sys

    requested = sys.argv[1:]
    if not requested:
        generate_sfx()
        generate_music()
        print("Generated original Gemora audio assets.")
        return

    sfx_names = []
    generate_music_clip = False
    for item in requested:
        name = os.path.basename(item)
        if name in ("enchanted_kingdom_loop.wav", "music"):
            generate_music_clip = True
        elif name in (
            "gem_select.wav",
            "gem_swap.wav",
            "invalid_swap.wav",
            "gem_match.wav",
            "magic_rocket.wav",
            "arcane_bomb.wav",
            "royal_orb.wav",
            "special_combo.wav",
            "cascade.wav",
            "frozen_tile.wav",
            "victory.wav",
            "defeat.wav",
            "ui_click.wav",
        ):
            sfx_names.append(name)
        else:
            raise SystemExit("Unknown audio asset: " + item)

    if sfx_names:
        generate_sfx(sfx_names)
    if generate_music_clip:
        generate_music()
    print("Generated selected Gemora audio assets.")


if __name__ == "__main__":
    main()
