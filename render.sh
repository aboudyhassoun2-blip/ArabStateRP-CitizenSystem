#!/bin/bash
# سكريبت تحويل ريلز شهر رجب إلى فيديو MP4
# المتطلبات: FFmpeg, Python3 (لـ generate_audio.py), Node.js (اختياري)

set -e

echo "🎬 بدء إنتاج فيديو شهر رجب..."

# 1. إنشاء ملفات الصوت الساكنة إذا لم تكن موجودة
if [ ! -d "audio" ]; then
    echo "⚠️  مجلد audio غير موجود. جاري إنشاء ملفات WAV ساكنة..."
    python3 generate_audio.py
fi

# 2. التحقق من وجود ملفات الصوت الستة
for i in 01 02 03 04 05 06; do
    if [ ! -f "audio/scene${i}.wav" ]; then
        echo "❌ ملف audio/scene${i}.wav غير موجود!"
        exit 1
    fi
done

# 3. إنشاء مجلدات الإخراج
mkdir -p media output

# 4. دمج الملفات الصوتية
echo "🔊 دمج الملفات الصوتية..."
printf "file '%s'\n" "$PWD/audio/scene01.wav" \
                       "$PWD/audio/scene02.wav" \
                       "$PWD/audio/scene03.wav" \
                       "$PWD/audio/scene04.wav" \
                       "$PWD/audio/scene05.wav" \
                       "$PWD/audio/scene06.wav" > output/audio_list.txt

ffmpeg -y -f concat -safe 0 -i output/audio_list.txt -c:a pcm_s16le output/narration.wav

NARRATION_DURATION=$(ffprobe -v error -show_entries format=duration -of default=noprint_wrappers=1:nokey=1 output/narration.wav)
echo "⏱ مدة التعليق الصوتي: ${NARRATION_DURATION} ثانية"

# 5. التحقق من ملف video.html
if [ ! -f "video.html" ]; then
    echo "❌ ملف video.html غير موجود!"
    exit 1
fi

# 6. إخراج الفيديو النهائي (مثال: استخدام video.html كصفحة HTML مع صوت)
# ملاحظة: هذا مثال بسيط. في الإنتاج الفعلي، يجب تسجيل المشهد بـ Playwright ثم دمجه.
echo "📋 لإنتاج الفيديو النهائي، يرجى تسجيل video.html بـ Playwright أو HyperFrames."
echo "   ثم استبدل media/recorded.mp4 في الأمر أدناه."

# 7. إنشاء manifest للتسجيل
cat > output/manifest.json << EOF
{
  "scenes": [
    {"file": "audio/scene01.wav", "duration": 4.0},
    {"file": "audio/scene02.wav", "duration": 7.0},
    {"file": "audio/scene03.wav", "duration": 6.0},
    {"file": "audio/scene04.wav", "duration": 8.0},
    {"file": "audio/scene05.wav", "duration": 9.0},
    {"file": "audio/scene06.wav", "duration": 8.0}
  ],
  "total_duration": 42.0,
  "video_html": "video.html",
  "output": "output/final.mp4"
}
EOF

echo "✅ تم إنشاء ملف manifest: output/manifest.json"
echo "✅ تم دمج الصوت في output/narration.wav"
echo "✅ جاهز للمتابعة بعد تسجيل المشهد في video.html"

echo "الخطوات التالية:"
echo "1. افتح video.html في متصفح Chrome/Edge"
echo "2. سجل الشاشة بدقة 1080x1920 لمدة ~42 ثانية"
echo "3. احفظ التسجيل باسم media/recorded.mp4"
echo "4. شغّل: ffmpeg -i media/recorded.mp4 -i output/narration.wav -c:v copy -c:a aac -b:a 192k -shortest output/final.mp4"