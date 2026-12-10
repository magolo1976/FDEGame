#!/usr/bin/env bash
# Offline re-render of the seven bundled ECO narrations.
set -euo pipefail

root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
model="${1:?Usage: bash VoiceRender.sh /absolute/path/to/es_ES-davefx-medium.onnx}"
python_cmd="${PYTHON:-python3}"
temp="$(mktemp -d)"
trap 'rm -rf -- "$temp"' EXIT
export OMP_NUM_THREADS=2 OPENBLAS_NUM_THREADS=2

for clip in "$root"/audio/day0[1-7].txt; do
    stem="$(basename -- "$clip" .txt)"
    "$python_cmd" -m piper --model "$model" --length-scale 1.01 --noise-scale 0.53 \
        --noise-w-scale 0.44 --sentence-silence 0.22 --output-file "$temp/$stem.wav" < "$clip"
    ffmpeg -y -hide_banner -loglevel error -i "$temp/$stem.wav" -ac 1 -ar 22050 \
        -af 'highpass=f=75,loudnorm=I=-18:LRA=7:TP=-1.5,afade=t=in:st=0:d=0.045,apad=pad_dur=0.15' \
        -c:a libvorbis -q:a 4 "$temp/$stem.ogg"
    ffprobe -v error -show_entries stream=codec_name,channels -of csv=p=0 "$temp/$stem.ogg" \
        | grep -Fxq 'vorbis,1'
    install -m 0644 "$temp/$stem.ogg" "$root/audio/$stem.ogg"
done
