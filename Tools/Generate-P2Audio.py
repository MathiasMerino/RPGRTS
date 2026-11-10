"""PRODUCTION 2.0 - banda sonora, ambientes y efectos originales de Cronicas de Aethernia.

Sintesis propia con numpy/scipy (aditiva, formantes, ruido filtrado y reverberacion por convolucion circular).
No usa muestras, SoundFonts ni servicios externos. Las piezas en bucle se renderizan de forma circular:
las colas de notas y de reverberacion envuelven al inicio, de modo que el bucle no tiene costura.
Uso: python Tools/Generate-P2Audio.py [--only nombre] [--force]
Estado artistico: composiciones piloto sintetizadas; la escucha y aprobacion humana siguen pendientes.
"""
from pathlib import Path
import argparse, hashlib, json, subprocess, sys, wave
import numpy as np
from scipy.signal import butter, sosfilt

ROOT = Path(__file__).resolve().parents[1]
DEST = ROOT / "ProyectoRPGRTS/Assets/23_Production2/Audio"
SR = 44100
PC = {"C": 0, "D": 2, "E": 4, "F": 5, "G": 7, "A": 9, "B": 11}


def midi(name):
    pitch, octave = name[:-1], int(name[-1])
    value = PC[pitch[0]] + (1 if "#" in pitch else 0) - (1 if "b" in pitch[1:] else 0)
    return 12 * (octave + 1) + value


def hz(m):
    return 440.0 * 2 ** ((m - 69) / 12)


def chord(name):
    minor = name.endswith("m")
    root = name[:-1] if minor else name
    r = PC[root[0]] + (1 if "#" in root else 0) - (1 if "b" in root[1:] else 0)
    return r, ([0, 3, 7] if minor else [0, 4, 7])


def fade(y, attack, release):
    n = len(y); a = max(1, min(n // 2, int(attack * SR))); r = max(1, min(n // 2, int(release * SR)))
    y[:a] *= np.linspace(0, 1, a) ** 1.5; y[-r:] *= np.linspace(1, 0, r) ** 1.5
    return y


def vibrato_phase(freq, n, depth, rate, delay, rng):
    t = np.arange(n) / SR
    v = 1 + depth * np.sin(2 * np.pi * rate * t + rng.uniform(0, 6.28)) * np.clip((t - delay) / .3, 0, 1)
    return 2 * np.pi * np.cumsum(freq * v) / SR


# ---------------- Instrumentos ----------------
def pluck(freq, dur, vel, rng, bright=1.0, ring=1.8):
    n = int((max(dur, .25) + ring) * SR); t = np.arange(n) / SR; y = np.zeros(n)
    for k in range(1, min(int(SR * .45 / freq), 22) + 1):
        amp = np.sin(k * np.pi * .21) / k ** (1.15 / bright)
        y += amp * np.sin(2 * np.pi * k * freq * (1 + .00035 * k * k) * t) * np.exp(-t * (1.1 + .22 * k ** 1.35) * (freq / 220) ** .35)
    return fade(y * vel, .002, .08)


def flute(freq, dur, vel, rng, **_):
    n = int((dur + .12) * SR); ph = vibrato_phase(freq, n, .0045, 5.1, .22, rng)
    y = np.sin(ph) + .26 * np.sin(2 * ph) + .08 * np.sin(3 * ph) + .025 * np.sin(4 * ph)
    lo, hi = min(freq * 1.8, 9000), min(freq * 5, 15000)
    breath = sosfilt(butter(2, [lo, hi], "bandpass", fs=SR, output="sos"), rng.standard_normal(n))
    env = np.ones(n); a = int(.055 * SR); env[:a] = np.linspace(0, 1.12, a); b = int(.09 * SR); env[a:a + b] = np.linspace(1.12, 1, b)
    return fade((y + .07 * breath) * env * vel * .55, .004, .11)


def _saw(ph, freq, rolloff, harmonics, formant=None):
    y = np.zeros(len(ph))
    for k in range(1, min(int(SR * .45 / freq), harmonics) + 1):
        amp = (1 / k) / (1 + (k * freq / rolloff) ** 2)
        if formant:
            amp *= formant(k * freq)
        y += amp * np.sin(k * ph)
    return y


def strings(freq, dur, vel, rng, **_):
    n = int((dur + .45) * SR); y = np.zeros(n)
    for cents in (-8, 0, 7):
        y += _saw(vibrato_phase(freq * 2 ** (cents / 1200), n, .003, 5.4 + cents * .02, .3, rng), freq, 2400, 16)
    return fade(y * vel * .22, min(.22, dur * .4), .42)


def cello(freq, dur, vel, rng, **_):
    n = int((dur + .25) * SR); body = lambda f: 1 + .9 * np.exp(-((f - 290) / 130) ** 2) + .5 * np.exp(-((f - 560) / 160) ** 2)
    y = _saw(vibrato_phase(freq, n, .0055, 5.6, .18, rng), freq, 1700, 20, body) + .5 * _saw(vibrato_phase(freq * 1.003, n, .004, 5.2, .2, rng), freq, 1500, 14, body)
    return fade(y * vel * .34, min(.08, dur * .3), .22)


def horn(freq, dur, vel, rng, **_):
    n = int((dur + .2) * SR); ph = vibrato_phase(freq, n, .0015, 4.6, .4, rng); t = np.arange(n) / SR; y = np.zeros(n)
    swell = .55 + .45 * np.clip(t / .12, 0, 1)
    for k in range(1, min(int(SR * .45 / freq), 12) + 1):
        y += np.sin(k * ph) / k ** 1.45 / (1 + (k * freq / 1300) ** 2) * (swell if k > 2 else 1)
    return fade(y * vel * .5, .06, .16)


def choir(freq, dur, vel, rng, **_):
    n = int((dur + .6) * SR); y = np.zeros(n)
    vowel = lambda f: np.exp(-((f - 640) / 190) ** 2) + .6 * np.exp(-((f - 1120) / 210) ** 2) + .22 * np.exp(-((f - 2650) / 420) ** 2) + .05
    for cents in (-11, -3, 4, 10):
        y += _saw(vibrato_phase(freq * 2 ** (cents / 1200), n, .006, 4.8 + cents * .03, .25, rng), freq, 6000, 28, vowel)
    return fade(y * vel * .3, min(.4, dur * .45), .55)


def drum(vel, rng, tone=88, decay=9, length=.45, noise=.3, cutoff=900):
    n = int(length * SR); t = np.arange(n) / SR
    body = np.sin(2 * np.pi * np.cumsum(tone * (1 + 1.4 * np.exp(-t * 42))) / SR) * np.exp(-t * decay)
    skin = sosfilt(butter(2, cutoff, "lowpass", fs=SR, output="sos"), rng.standard_normal(n)) * np.exp(-t * 28)
    return fade((body + noise * skin) * vel, .001, .03)


def taiko(vel, rng):
    return drum(vel, rng, tone=54, decay=4.6, length=1.0, noise=.5, cutoff=600)


def tap(vel, rng):
    n = int(.13 * SR); t = np.arange(n) / SR
    y = sosfilt(butter(2, [700, 3200], "bandpass", fs=SR, output="sos"), rng.standard_normal(n)) * np.exp(-t * 46) + .5 * np.sin(2 * np.pi * 310 * t) * np.exp(-t * 38)
    return fade(y * vel, .001, .02)


def shaker(vel, rng):
    n = int(.09 * SR); t = np.arange(n) / SR
    return fade(sosfilt(butter(2, 5200, "highpass", fs=SR, output="sos"), rng.standard_normal(n)) * np.exp(-t * 55) * vel * .5, .003, .02)


# ---------------- Mezcla circular ----------------
class Mix:
    def __init__(self, seconds, seed, loop=True):
        self.n = int(round(seconds * SR)); self.dry = np.zeros((2, self.n)); self.send = np.zeros((2, self.n)); self.rng = np.random.default_rng(seed); self.loop = loop; self.air = 0.0

    def add(self, y, at, gain=1.0, pan=0.0, send=.25):
        start = int(round(at * SR)); left, right = np.cos((pan + 1) * np.pi / 4), np.sin((pan + 1) * np.pi / 4)
        if not self.loop:
            y = y[:max(0, self.n - start)]
        index = (start + np.arange(len(y))) % self.n
        for channel, weight in ((0, left), (1, right)):
            np.add.at(self.dry[channel], index, y * gain * weight); np.add.at(self.send[channel], index, y * gain * weight * send)

    def render(self, reverb_time=2.3, wet=1.0, target_rms=.10):
        m = int(min(reverb_time * 1.3, self.n / SR) * SR); t = np.arange(m) / SR; out = self.dry.copy()
        for channel in (0, 1):
            ir = np.random.default_rng(77 + channel).standard_normal(m) * np.exp(-t * 6.9 / reverb_time)
            ir = sosfilt(butter(2, [180, 5200], "bandpass", fs=SR, output="sos"), ir); ir[:int(.018 * SR)] = 0; ir /= np.sqrt(np.sum(ir ** 2))
            padded = np.zeros(self.n); padded[:m] = ir
            if self.loop:
                out[channel] += wet * np.fft.irfft(np.fft.rfft(self.send[channel]) * np.fft.rfft(padded), self.n)
            else:
                size = self.n + m; out[channel] += wet * np.fft.irfft(np.fft.rfft(self.send[channel], size) * np.fft.rfft(ir, size), size)[:self.n]
        def circular(x, sos):
            return sosfilt(sos, np.concatenate([x, x], axis=1), axis=1)[:, self.n:] if self.loop else sosfilt(sos, x, axis=1)
        out = circular(out, butter(2, 32, "highpass", fs=SR, output="sos"))
        # Realce de presencia y aire: la sintesis aditiva queda oscura sin el.
        out = out + self.air * circular(out, butter(1, 2600, "highpass", fs=SR, output="sos"))
        out *= target_rms / max(1e-9, np.sqrt(np.mean(out ** 2)))
        out = np.tanh(out * 1.6) / 1.6
        peak = np.max(np.abs(out))
        if peak > .89:
            out *= .89 / peak
        if not self.loop:
            tail = int(.25 * SR); out[:, -tail:] *= np.linspace(1, 0, tail)
        return out


class Song(Mix):
    def __init__(self, bpm, beats_per_bar, bars, seed, loop=True, tail=0.0):
        self.bpm, self.bpb, self.bars = bpm, beats_per_bar, bars
        super().__init__(bars * beats_per_bar * 60 / bpm + tail, seed, loop); self.air = 1.0

    def sec(self, beats):
        return beats * 60 / self.bpm

    def note(self, instrument, m, beat, beats, gain, pan, send, legato=1.0, **kw):
        human = self.rng.normal(0, .006); vel = 1 + self.rng.normal(0, .06)
        self.add(instrument(hz(m), self.sec(beats) * legato, vel, self.rng, **kw), max(0, self.sec(beat) + human), gain, pan, send)

    def line(self, instrument, score, bar, gain, pan=0.0, send=.3, octave=0, legato=1.0, **kw):
        beat = bar * self.bpb
        for index, measure in enumerate(score.split("|")):
            total = 0.0
            for token in measure.split():
                name, _, length = token.partition(":"); length = float(length) if length else 1.0
                if name != "r":
                    self.note(instrument, midi(name) + 12 * octave, beat + total, length, gain, pan, send, legato, **kw)
                total += length
            if abs(total - self.bpb) > 1e-6:
                raise ValueError(f"compas {bar + index} suma {total}, se esperaba {self.bpb}: {measure}")
            beat += self.bpb

    def tones(self, name, octave):
        root, steps = chord(name); base = 12 * (octave + 1) + root
        return [base + s for s in steps] + [base + 12 + s for s in steps] + [base + 24]

    def arp(self, instrument, chords, bar, pattern, step, octave, gain, pan=0.0, send=.25, legato=1.0, **kw):
        for index, name in enumerate(chords):
            tones = self.tones(name, octave)
            for i in range(int(round(self.bpb / step))):
                degree = pattern[i % len(pattern)]
                if degree is not None:
                    self.note(instrument, tones[degree], (bar + index) * self.bpb + i * step, step, gain * (1.12 if i == 0 else 1), pan, send, legato, **kw)

    def pad(self, instrument, chords, bar, octave, gain, pan=0.0, send=.4, voicing=(0, 1, 2)):
        index = 0
        while index < len(chords):
            run = 1
            while index + run < len(chords) and chords[index + run] == chords[index]:
                run += 1
            tones = self.tones(chords[index], octave)
            for v, degree in enumerate(voicing):
                self.note(instrument, tones[degree], (bar + index) * self.bpb, run * self.bpb, gain, pan + (v - 1) * .25, send)
            index += run

    def bass(self, instrument, chords, bar, rhythm, octave, gain, pan=0.0, send=.15, **kw):
        for index, name in enumerate(chords):
            tones = self.tones(name, octave)
            for beat, length, degree in rhythm:
                self.note(instrument, tones[degree], (bar + index) * self.bpb + beat, length, gain, pan, send, **kw)

    def perc(self, pattern, bar, bars):
        for index in range(bars):
            for beat, maker, gain, pan in pattern:
                self.add(maker(1 + self.rng.normal(0, .08), self.rng), max(0, self.sec((bar + index) * self.bpb + beat) + self.rng.normal(0, .004)), gain, pan, .2)


# ---------------- Composiciones ----------------
# Motivo de Aethernia: quinta ascendente y paso (sol-do-re-mi | re-ti-do). Reaparece en aldea, caminos y tema principal.
def human_village():
    s = Song(96, 3, 32, 11)
    A = "G D Em C G Em C D".split(); A2 = "G D Em C Am D G G".split(); B = "C G Am Em C G D D".split()
    s.arp(pluck, A + A2 + B + A2, 0, [0, 2, 4, 5, 4, 2], .5, 2, .34, -.25, .22)
    s.bass(pluck, A + A2 + B + A2, 0, [(0, 2, 0)], 1, .42, .05, .12, bright=.7, ring=2.4)
    s.pad(strings, A2 + B + A2, 8, 3, .20, 0, .45)
    s.arp(pluck, B, 16, [3, 4, 5, 6, 5, 4], .5, 3, .16, .45, .4, bright=1.4)
    melody = "D5 G5 A5 | B5:1.5 A5:.5 F#5 | G5:2 E5 | E5:1.5 D5:.5 C5 | D5 G5 B5 | B5:1.5 A5:.5 G5 | G5 E5 G5 | A5:2 r"
    answer = "D5 G5 A5 | B5:1.5 A5:.5 F#5 | G5 B5 E6 | E6:1.5 D6:.5 C6 | C6 A5 E5 | F#5 A5 D6 | B5:2 A5 | G5:3"
    s.line(flute, melody, 0, .30, .2, .35, legato=.95); s.line(flute, answer, 8, .30, .2, .35, legato=.95)
    s.line(cello, "E4 G4 C5 | B4:2 G4 | A4 C5 E5 | E5:1.5 D5:.5 B4 | C5 E5 G5 | G5:1.5 F#5:.5 D5 | D5 E5 F#5 | A5:2 r", 16, .30, -.15, .35, octave=-1, legato=.98)
    s.line(flute, answer, 24, .28, .2, .35, legato=.95); s.line(pluck, answer, 24, .15, .5, .4, octave=-1, bright=1.4)
    s.perc([(0, drum, .22, -.1), (1, tap, .07, .3), (2, tap, .09, .35)], 8, 24); s.perc([(1.5, shaker, .05, -.4), (2.5, shaker, .04, -.4)], 16, 16)
    return s.render(2.2)


def exploration():
    s = Song(84, 4, 24, 12)
    A = "Dm Dm C G Dm F C Am".split(); B = "F C G Dm F C Am Am".split(); A2 = "Dm Dm C G Dm F C Dm".split()
    s.arp(pluck, A + B + A2, 0, [0, 2, 3, 4, 5, 4, 3, 2], .5, 2, .26, .3, .35, bright=1.3)
    s.pad(strings, A + B + A2, 0, 3, .19, 0, .5); s.bass(cello, A + B + A2, 0, [(0, 3.5, 0)], 1, .22, -.1, .3)
    s.line(cello, "A3 D4 E4 F4 | E4:1.5 C4:.5 D4:2 | E4 G4 E4 C4 | D4:1.5 B3:.5 G3:2 | A3 D4 E4 F4 | A4:2 F4 C4 | G4:1.5 E4:.5 C4:2 | A3 C4 E4:2", 0, .34, -.2, .38, legato=.98)
    s.line(flute, "C5 F5 A5:2 | G5:1.5 E5:.5 C5:2 | D5 G5 B5:2 | A5:1.5 F5:.5 D5:2 | C5 F5 A5 C6 | C6:1.5 G5:.5 E5:2 | E5 C5 A4:2 | A4:2 r:2", 8, .28, .25, .4, legato=.96)
    last = "A4 D5 E5 F5 | E5:1.5 C5:.5 D5:2 | E5 G5 E5 C5 | D5:1.5 B4:.5 G4:2 | A4 D5 E5 F5 | A5:2 F5 C5 | G5:1.5 E5:.5 C5:2 | D5:4"
    s.line(flute, last, 16, .28, .25, .4, legato=.96); s.line(cello, last, 16, .24, -.2, .38, octave=-1, legato=.98)
    s.perc([(0, drum, .2, -.1), (1.5, tap, .06, .3), (2, drum, .11, -.1), (3, tap, .07, .3), (3.5, tap, .04, .35)], 4, 20)
    return s.render(2.6)


def rpg_combat():
    s = Song(330, 6, 48, 13)
    P = "Dm Dm Bb C Dm Dm Gm A F C Bb A Dm Bb Gm A".split()
    s.bass(cello, P * 3, 0, [(0, 1, 0), (2, 1, 0), (3, 1, 2), (5, 1, 0)], 1, .30, -.1, .2, legato=.6)
    s.pad(strings, P * 3, 0, 3, .15, 0, .4); s.pad(choir, P, 32, 3, .10, 0, .55)
    s.perc([(0, taiko, .42, 0), (3, taiko, .30, .1), (2, tap, .10, .3), (5, tap, .12, -.3), (4, tap, .06, .3)], 0, 48)
    s.perc([(i, shaker, .05 if i % 3 else .08, .45) for i in range(6)], 16, 32)
    t1 = "D4:3 F4:3 | A4:4 G4 F4 | F4:3 D4:3 | E4:4 G4:2 | A4:3 D5:3 | F5:4 E5 D5 | D5:3 Bb4:3 | C#5:4 A4:2"
    t2 = "C5:3 F5:3 | E5:4 C5:2 | D5:3 F5:3 | E5:6 | D5:2 A4 D5:2 F5 | F5:3 D5:3 | G5:2 F5 D5:3 | C#5:3 E5:3"
    s.line(cello, t1 + " | " + t2, 0, .30, -.15, .3, octave=-1, legato=.92)
    s.line(horn, t1 + " | " + t2, 16, .30, .1, .35, legato=.95)
    s.line(horn, t1 + " | " + t2, 32, .28, .1, .35, legato=.95); s.line(flute, t1 + " | " + t2, 32, .20, .3, .4, octave=1, legato=.9)
    return s.render(1.8, target_rms=.115)


def main_theme():
    s = Song(72, 4, 16, 14)
    P = "G D Em C G D C D Em C G D C D G G".split()
    s.pad(strings, P, 0, 3, .20, 0, .5); s.pad(choir, P[8:], 8, 3, .10, 0, .6); s.bass(cello, P, 0, [(0, 3.6, 0)], 1, .24, 0, .3)
    s.arp(pluck, P, 0, [0, 2, 3, 4, 5, 4, 3, 2], .5, 2, .20, .35, .4, bright=1.4)
    theme = "D4 G4 A4 B4 | A4:1.5 F#4:.5 D4:2 | G4 B4 E5:2 | E5:1.5 D5:.5 C5:2 | D5 G5 A5 B5 | A5:2 F#5:2 | G5 E5 C5:2 | D5:3 r"
    rise = "E5 G5 B5:2 | C6:1.5 B5:.5 G5:2 | B5 G5 D5:2 | F#5 A5 D6:2 | E6:2 C6:2 | D6:1.5 C6:.5 A5:2 | B5 A5 G5:2 | G5:4"
    s.line(horn, theme, 0, .34, -.1, .4, legato=.97); s.line(flute, theme[theme.index("D5 G5"):], 4, .22, .25, .4, legato=.96)
    s.line(flute, rise, 8, .28, .25, .4, legato=.96); s.line(horn, rise, 8, .26, -.1, .4, octave=-1, legato=.97)
    s.perc([(0, taiko, .30, 0), (2, drum, .12, .1)], 4, 12); s.perc([(3, tap, .07, .3), (3.5, tap, .06, .3)], 8, 8)
    return s.render(2.8)


def rts_war():
    s = Song(126, 4, 24, 15)
    P = "Dm Dm C C Bb Bb A A Dm F C Gm Bb C Dm Dm".split(); Q = P + P[:8]
    s.bass(cello, Q, 0, [(i * .5, .5, 0 if i % 4 else 2) for i in range(8)], 1, .24, -.1, .2, legato=.55)
    s.pad(strings, Q, 0, 3, .15, 0, .4); s.pad(choir, P[:8], 16, 3, .11, 0, .55)
    s.perc([(0, taiko, .44, 0), (1.5, taiko, .30, .1), (2.5, taiko, .34, -.1), (1, tap, .13, .3), (3, tap, .15, .3), (3.5, tap, .08, .35)], 0, 24)
    theme = "D4:2 A4:2 | F4:1.5 E4:.5 D4:2 | E4:2 G4:2 | C5:3 r | D5:2 Bb4:2 | F4:1.5 G4:.5 Bb4:2 | A4:2 C#5:2 | E5:3 r"
    second = "D5:2 F5:2 | A5:1.5 G5:.5 F5:2 | E5:2 G5:2 | D5:2 Bb4:2 | F5:2 D5:2 | E5:2 G5:2 | A5:1.5 G5:.5 F5 E5 | D5:4"
    s.line(horn, theme + " | " + second, 0, .34, 0, .35, legato=.96); s.line(horn, theme, 16, .30, 0, .35, octave=1, legato=.96); s.line(flute, theme, 16, .18, .3, .4, octave=1, legato=.92)
    return s.render(1.9, target_rms=.118)


def tavern():
    s = Song(360, 6, 32, 16)
    P = "D D G A D D A D G D G A D G A D".split()
    tune = ("D5 F#5 A5 D6 A5 F#5 | E5 F#5 A5 F#5:2 D5 | G5 B5 D6 B5 G5 B5 | A5 C#6 E6 C#6:2 A5 | D6 A5 F#5 D5 F#5 A5 | B5 A5 F#5 A5:2 F#5 | E5 A5 C#6 E6 C#6 A5 | D6:3 D5:3 | "
            "G5 B5 D6 G6 D6 B5 | A5 F#5 D5 F#5 A5 D6 | B5 G5 B5 D6 B5 G5 | A5 C#6 E6 A5:3 | D6 A5 F#5 D5 F#5 A5 | G5 B5 D6 B5:2 G5 | A5 C#6 E6 C#6 A5 E5 | D5:6")
    s.line(flute, tune, 0, .26, .2, .25, legato=.8); s.line(flute, tune, 16, .24, .2, .25, legato=.8); s.line(pluck, tune, 16, .20, -.4, .25, octave=-1, bright=1.5)
    for beat, degree in ((0, 0), (2, 3), (3, 2), (5, 4)):
        s.bass(pluck, P * 2, 0, [(beat, 1, degree)], 2, .22, -.3, .18, bright=1.1)
    s.bass(cello, P, 16, [(0, 2.6, 0), (3, 2.6, 2)], 1, .22, 0, .2, legato=.7)
    s.perc([(0, drum, .30, 0), (2, tap, .10, .3), (3, drum, .20, 0), (5, tap, .12, .3)] + [(i, shaker, .05, -.45) for i in range(6)], 0, 32)
    return s.render(1.3, target_rms=.11)


def dungeon():
    s = Song(54, 4, 12, 17)
    P = "Dm Dm Eb Dm Gm Dm Eb A Dm Bb Eb Dm".split()
    s.pad(strings, P, 0, 2, .22, 0, .7, voicing=(0, 2, 3)); s.pad(choir, P, 0, 2, .08, 0, .8, voicing=(0, 2, 3))
    s.line(pluck, "D3:2 A3:2 | r F3 D3:2 | Eb3:2 Bb3:2 | r:2 A3:2 | G3:2 D4:2 | r A3 F3:2 | Eb3:2 G3:2 | r:2 E3:2 | D3:2 A3:2 | r:2 Bb3:2 | Eb3:2 G3:2 | r:2 D3:2", 0, .26, .3, .7, bright=.8, ring=3)
    s.line(cello, "A3:4 | Bb3:2 A3:2 | G3:4 | F3:2 D3:2 | D4:3 C4 | A3:4 | Bb3:3 G3 | A3:4 | r:4 | F3:2 D3:2 | Eb3:4 | D3:4", 0, .22, -.2, .6, legato=1)
    s.perc([(0, taiko, .26, 0)], 0, 12); s.perc([(2.5, tap, .04, .5)], 2, 9)
    return s.render(3.6, wet=1.5, target_rms=.085)


def mystery():
    s = Song(60, 4, 8, 18)
    P = "Am F Am E Am F Dm E".split()
    s.arp(pluck, P, 0, [0, 2, 3, 4, 6, 4, 3, 2], .5, 3, .22, .3, .6, bright=1.5, ring=2.6)
    s.pad(choir, P, 0, 3, .11, 0, .7); s.pad(strings, P, 0, 2, .14, 0, .6, voicing=(0, 2, 3))
    s.line(flute, "E5:3 r | F5:2 A5:2 | E5:4 | G#5:2 B5:2 | C6:3 B5 | A5:2 F5:2 | D5:2 F5:2 | E5:4", 0, .22, .2, .6, legato=.98)
    return s.render(3.2, wet=1.4, target_rms=.085)


def victory():
    s = Song(120, 4, 3, 19, loop=False, tail=2.5)
    s.line(horn, "D4:.5 G4:.5 B4:.5 D5:1.5 B4:.5 D5:.5 | G5:4 | r:4", 0, .40, 0, .4); s.line(flute, "r:1.5 D6:1.5 B5:.5 D6:.5 | G6:4 | r:4", 0, .22, .3, .4)
    s.pad(strings, ["G", "G"], 0, 3, .22, 0, .5); s.pad(strings, ["C", "G"], 0, 2, .12, 0, .5); s.arp(pluck, ["G"], 1, [0, 1, 2, 3, 4, 5, 6, 6], .25, 3, .18, .4, .5, bright=1.5)
    s.perc([(0, taiko, .40, 0), (1.5, tap, .12, .3), (4, taiko, .46, 0)], 0, 1)
    return s.render(2.4, target_rms=.12)


def defeat():
    s = Song(66, 4, 3, 20, loop=False, tail=2.5)
    s.line(cello, "A4 F4 D4 Bb3 | A3:4 | r:4", 0, .38, -.1, .5, legato=1); s.pad(strings, ["Dm", "Dm"], 0, 2, .22, 0, .6, voicing=(0, 2, 3)); s.pad(choir, ["Dm", "Dm"], 0, 2, .08, 0, .7)
    s.perc([(0, taiko, .34, 0)], 0, 2)
    return s.render(3.2, wet=1.3, target_rms=.10)


# ---------------- Ambientes y efectos ----------------
def shaped_noise(n, rng, shape):
    spectrum = np.fft.rfft(rng.standard_normal(n)); f = np.fft.rfftfreq(n, 1 / SR)
    y = np.fft.irfft(spectrum * shape(np.maximum(f, 1)), n)
    return y / np.max(np.abs(y))


def slow(n, rng, cycles):
    t = np.arange(n) / n; return sum(np.sin(2 * np.pi * (c * t + rng.uniform())) for c in cycles) / len(cycles) * .5 + .5


def chirp(rng):
    notes = []
    base = rng.uniform(2600, 5200); count = rng.integers(2, 6); gap = rng.uniform(.07, .16)
    for i in range(count):
        n = int(rng.uniform(.05, .11) * SR); t = np.arange(n) / SR; sweep = base * (1 + rng.uniform(-.25, .35) * t / t[-1]) + 300 * np.sin(2 * np.pi * rng.uniform(18, 40) * t)
        notes.append((i * gap, np.sin(2 * np.pi * np.cumsum(sweep) / SR) * np.hanning(n)))
    y = np.zeros(int((count * gap + .2) * SR))
    for at, note in notes:
        start = int(at * SR); y[start:start + len(note)] += note
    return y


def anvil(vel, rng):
    n = int(.9 * SR); t = np.arange(n) / SR; y = np.zeros(n)
    for f, a, d in ((1180, 1, 7), (2870, .7, 9), (4310, .5, 12), (5590, .35, 15), (7230, .2, 20)):
        y += a * np.sin(2 * np.pi * f * (1 + rng.normal(0, .004)) * t) * np.exp(-t * d)
    return fade((y + sosfilt(butter(2, 2500, "highpass", fs=SR, output="sos"), rng.standard_normal(n)) * np.exp(-t * 90)) * vel * .4, .0005, .05)


def ambience_village():
    m = Mix(32, 31); rng = m.rng; n = m.n
    for pan in (-.6, .6):
        m.add(shaped_noise(n, rng, lambda f: 1 / (1 + (f / 420) ** 2)) * (.35 + .65 * slow(n, rng, (1, 2, 3))) * .5, 0, 1, pan, .1)
    m.add(shaped_noise(n, rng, lambda f: np.exp(-((np.log(f) - np.log(2600)) / .7) ** 2)) * (.2 + .8 * slow(n, rng, (2, 5))) * .12, 0, 1, 0, .1)
    for _ in range(11):
        m.add(chirp(rng), rng.uniform(0, 32), rng.uniform(.03, .09), rng.uniform(-.9, .9), .5)
    for start in (5.5, 19.0, 27.5):
        for i in range(rng.integers(2, 4)):
            m.add(sosfilt(butter(2, 2600, "lowpass", fs=SR, output="sos"), anvil(1, rng)), start + i * .62 + rng.normal(0, .02), .06, .55, .9)
    return m.render(1.6, target_rms=.045)


def ambience_forest():
    m = Mix(32, 32); rng = m.rng; n = m.n
    for pan in (-.7, .7):
        m.add(shaped_noise(n, rng, lambda f: np.exp(-((np.log(f) - np.log(1800)) / .9) ** 2)) * (.25 + .75 * slow(n, rng, (1, 3, 4))) * .5, 0, 1, pan, .15)
    m.add(shaped_noise(n, rng, lambda f: 1 / (1 + (f / 250) ** 2)) * .35, 0, 1, 0, .1)
    for _ in range(22):
        m.add(chirp(rng), rng.uniform(0, 32), rng.uniform(.03, .11), rng.uniform(-1, 1), .6)
    return m.render(2.0, target_rms=.045)


def ambience_dungeon():
    m = Mix(24, 33); rng = m.rng; n = m.n
    m.add(shaped_noise(n, rng, lambda f: np.exp(-((f - 55) / 35) ** 2)) * (.5 + .5 * slow(n, rng, (1, 2))), 0, 1, 0, .3)
    m.add(shaped_noise(n, rng, lambda f: 1 / (1 + (f / 300) ** 2)) * .12, 0, 1, 0, .4)
    for _ in range(9):
        length = int(.25 * SR); t = np.arange(length) / SR; f = rng.uniform(1300, 2600)
        m.add(np.sin(2 * np.pi * f * (1 + .6 * np.exp(-t * 60)) * t) * np.exp(-t * 35), rng.uniform(0, 24), rng.uniform(.03, .08), rng.uniform(-.8, .8), 1.5)
    return m.render(3.8, wet=1.6, target_rms=.04)


def ambience_fire():
    m = Mix(10, 34); rng = m.rng; n = m.n
    m.add(shaped_noise(n, rng, lambda f: 1 / (1 + (f / 350) ** 2)) * (.6 + .4 * slow(n, rng, (3, 7, 11))), 0, 1, 0, .05)
    crackle = np.zeros(n); hits = rng.integers(0, n, 260); crackle[hits] = rng.uniform(.2, 1, 260) ** 3
    crackle = sosfilt(butter(2, [1500, 7000], "bandpass", fs=SR, output="sos"), np.concatenate([crackle, crackle]))[n:]
    m.add(crackle / np.max(np.abs(crackle)) * 1.2, 0, 1, 0, .05)
    return m.render(.6, wet=.4, target_rms=.045)


def effect(seconds, seed, build, rms=.09, reverb=.9):
    m = Mix(seconds, seed, loop=False); build(m, m.rng); return m.render(reverb, wet=.6, target_rms=rms)


def footstep(seed):
    def build(m, rng):
        n = int(.22 * SR); t = np.arange(n) / SR
        thump = np.sin(2 * np.pi * np.cumsum(rng.uniform(62, 78) * (1 + np.exp(-t * 60))) / SR) * np.exp(-t * 34)
        scuff = sosfilt(butter(2, [rng.uniform(500, 800), rng.uniform(2600, 3600)], "bandpass", fs=SR, output="sos"), rng.standard_normal(n)) * np.exp(-t * rng.uniform(22, 32))
        m.add(fade(thump * .7 + scuff * .5, .001, .04), .005, 1, 0, .1)
    return effect(.3, seed, build, .06, .4)


def door(m, rng):
    n = int(.7 * SR); t = np.arange(n) / SR; f = 170 + 90 * t / t[-1] + 12 * np.sin(2 * np.pi * 9 * t)
    creak = np.sign(np.sin(2 * np.pi * np.cumsum(f) / SR)) * (.5 + .5 * np.sin(2 * np.pi * 23 * t)) * np.hanning(n)
    m.add(sosfilt(butter(2, [300, 2400], "bandpass", fs=SR, output="sos"), creak) * .5, 0, 1, 0, .3); m.add(drum(1, rng, tone=70, decay=14, length=.35, noise=.8, cutoff=700), .72, 1, 0, .3)


def order(m, rng):
    for i, name in enumerate(("D5", "A5")):
        m.add(pluck(hz(midi(name)), .12, 1, rng, bright=1.5, ring=.5), i * .09, .8, 0, .3)


def notify(m, rng):
    for i, name in enumerate(("G5", "B5", "D6")):
        m.add(pluck(hz(midi(name)), .2, 1, rng, bright=1.6, ring=.9), i * .11, .7, 0, .5)


def construct(m, rng):
    for i in range(3):
        m.add(drum(1, rng, tone=180, decay=30, length=.2, noise=1.2, cutoff=2400), i * .27 + rng.normal(0, .01), 1 - i * .15, 0, .25)


def march(m, rng):
    for i in range(4):
        m.add(drum(1, rng, tone=66, decay=30, length=.2, noise=1.0, cutoff=900), i * .19, .8 if i % 2 else 1, (-.3, .3)[i % 2], .2)


CATALOG = {
    "Music/Mus_HumanVillage": human_village, "Music/Mus_Exploration": exploration, "Music/Mus_RpgCombat": rpg_combat, "Music/Mus_MainTheme": main_theme,
    "Music/Mus_RtsWar": rts_war, "Music/Mus_Tavern": tavern, "Music/Mus_Dungeon": dungeon, "Music/Mus_Mystery": mystery,
    "Music/Stg_Victory": victory, "Music/Stg_Defeat": defeat,
    "Ambience/Amb_VillageDay": ambience_village, "Ambience/Amb_Forest": ambience_forest, "Ambience/Amb_Dungeon": ambience_dungeon, "Ambience/Amb_Fire": ambience_fire,
    "Sfx/Sfx_Step1": lambda: footstep(41), "Sfx/Sfx_Step2": lambda: footstep(42), "Sfx/Sfx_Step3": lambda: footstep(43), "Sfx/Sfx_Step4": lambda: footstep(44),
    "Sfx/Sfx_Door": lambda: effect(1.3, 45, door), "Sfx/Sfx_Anvil": lambda: effect(1.2, 46, lambda m, rng: m.add(anvil(1, rng), .005, 1, 0, .5)),
    "Sfx/Sfx_Order": lambda: effect(.8, 47, order), "Sfx/Sfx_Notify": lambda: effect(1.4, 48, notify, reverb=1.4),
    "Sfx/Sfx_Build": lambda: effect(1.0, 49, construct), "Sfx/Sfx_UnitMove": lambda: effect(.95, 50, march, .07),
}


def main():
    parser = argparse.ArgumentParser(); parser.add_argument("--only", default=""); parser.add_argument("--force", action="store_true"); args = parser.parse_args()
    import imageio_ffmpeg
    encoder = imageio_ffmpeg.get_ffmpeg_exe(); report_path = DEST / "P2AudioReport.json"
    report = json.loads(report_path.read_text(encoding="utf-8")) if report_path.exists() else {}
    for name, build in CATALOG.items():
        target = DEST / (name + ".ogg")
        if args.only and args.only not in name:
            continue
        if target.exists() and not args.force:
            print("conservado", name); continue
        audio = build(); target.parent.mkdir(parents=True, exist_ok=True)
        pcm = (np.clip(audio.T, -1, 1) * 32767).astype("<i2"); temp = target.with_suffix(".tmp.wav")
        with wave.open(str(temp), "wb") as w:
            w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes(pcm.tobytes())
        subprocess.run([encoder, "-y", "-loglevel", "error", "-i", str(temp), "-c:a", "libvorbis", "-q:a", "5", str(target)], check=True)
        temp.unlink()
        seam = float(np.max(np.abs(audio[:, 0] - audio[:, -1]))); mono = audio.mean(axis=0)
        spectrum = np.abs(np.fft.rfft(mono)) ** 2; freqs = np.fft.rfftfreq(len(mono), 1 / SR)
        report[name] = {"seconds": round(audio.shape[1] / SR, 3), "peak": round(float(np.max(np.abs(audio))), 3), "rms_db": round(float(20 * np.log10(np.sqrt(np.mean(audio ** 2)))), 1),
                        "seam": round(seam, 4), "centroid_hz": int(np.sum(freqs * spectrum) / np.sum(spectrum)), "kb": round(target.stat().st_size / 1024),
                        "sha256": hashlib.sha256(target.read_bytes()).hexdigest()[:16]}
        print(name, report[name])
    report_path.write_text(json.dumps(report, indent=1, sort_keys=True), encoding="utf-8")


if __name__ == "__main__":
    sys.exit(main())
