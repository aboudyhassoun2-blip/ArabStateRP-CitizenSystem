#!/usr/bin/env python3
"""
سكريبت توليد ملفات WAV ساكنة (placeholder) بمدد المشاهد الستة.
الاستخدام: python3 generate_audio.py
"""
import wave
import struct
import os

# المهام: (اسم الملف، المدة بالثواني)
TASKS = [
    ("audio/scene01.wav", 4.0),
    ("audio/scene02.wav", 7.0),
    ("audio/scene03.wav", 6.0),
    ("audio/scene04.wav", 8.0),
    ("audio/scene05.wav", 9.0),
    ("audio/scene06.wav", 8.0),
]

SAMPLE_RATE = 44100
CHANNELS = 1  # mono
AMPLITUDE = 0  # صمت (0) — استبدل 0.2 لصوت خفيف مؤقت

def create_silent_wav(filepath, duration):
    os.makedirs(os.path.dirname(filepath), exist_ok=True)
    with wave.open(filepath, 'w') as wav:
        wav.setnchannels(CHANNELS)
        wav.setsampwidth(2)  # 16-bit
        wav.setframerate(SAMPLE_RATE)
        num_frames = int(SAMPLE_RATE * duration)
        frames = b'\x00\x00' * num_frames  # صمت
        wav.writeframes(frames)

def main():
    for filepath, duration in TASKS:
        create_silent_wav(filepath, duration)
        print(f"✅ تم إنشاء {filepath} ({duration}s)")

if __name__ == "__main__":
    main()
