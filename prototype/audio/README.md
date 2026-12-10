# Voz de ECO · piloto

Siete introducciones narradas en castellano peninsular, una por misión. Los Ogg Vorbis están incluidos: el juego reproduce los archivos localmente, sin descargar el modelo y sin usar la red, una clave ni un micrófono. Son líneas narrativas e indicaciones **preescritas**; no generan conversación ni transcriben al jugador. La lección escrita sigue siendo la referencia completa y permite jugar sin audio. El texto exacto de cada narración está en su `.txt`; «punto net», «C sostenido» y «ese cu ele» son grafías para controlar la pronunciación.

## Procedencia y regeneración

- Guiones originales para FDE Game, basados en `docs/GUION_SEMANA_01.md`.
- Sintetizados localmente con [Piper TTS](https://github.com/OHF-Voice/piper1-gpl), versión `1.9.0`, y la voz [`es_ES-davefx-medium`](https://huggingface.co/rhasspy/piper-voices/tree/1f265c6bbb3612a8581fc384c91b23fe0b5a0297/es/es_ES/davefx/medium). La [ficha de esa revisión](https://huggingface.co/rhasspy/piper-voices/blob/1f265c6bbb3612a8581fc384c91b23fe0b5a0297/es/es_ES/davefx/medium/MODEL_CARD) indica que su conjunto de datos está bajo CC0. El [catálogo de voces](https://huggingface.co/rhasspy/piper-voices) indica licencia MIT; el motor Piper es GPL. **No se incluye** ni el modelo ni el motor en este repositorio: solo los guiones y los archivos de audio sintetizado.
- Obtén el `.onnx` y su `.onnx.json` de la revisión enlazada, instala `piper-tts==1.9.0` en un entorno de trabajo y usa FFmpeg con `libvorbis`. Ejecuta `bash prototype/tools/VoiceRender.sh /ruta/absoluta/es_ES-davefx-medium.onnx`. La inferencia se hace sin red una vez preparados estos materiales. Las variaciones del sintetizador pueden cambiar ligeramente la duración.

| Material externo | SHA-256 |
| --- | --- |
| `es_ES-davefx-medium.onnx` | `6658b03b1a6c316ee4c265a9896abc1393353c2d9e1bca7d66c2c442e222a917` |
| `es_ES-davefx-medium.onnx.json` | `0e0dda87c732f6f38771ff274a6380d9252f327dca77aa2963d5fbdf9ec54842` |

## Comprobación en Godot

Con los recursos ya importados, ejecuta desde la raíz del repositorio:

```sh
godot --headless --audio-driver Dummy --path prototype --script res://tools/VoiceSmoke.gd
```

La prueba carga cada archivo como `AudioStreamOggVorbis`, comprueba que no se repite y verifica que el reproductor puede iniciarlo y detenerlo. Los archivos pesan alrededor de 1,1 MB en total y duran entre 22 y 26 segundos.
