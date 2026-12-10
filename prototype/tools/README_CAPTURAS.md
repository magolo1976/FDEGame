# Capturas de FDE Game

Las capturas del piloto se obtienen del juego ejecutado, no de las ilustraciones por separado. Para generar una por misión, sigue el modo gráfico de [PilotQA](PilotQA.md). Los PNG incluyen la interfaz y los puntos interactivos dibujados por Godot.

Para una comprobación rápida del prólogo, con Godot 4.3 .NET, el proyecto compilado y una pantalla gráfica disponible:

```sh
XDG_DATA_HOME="$(mktemp -d)" godot --path prototype --script res://tools/Capture.gd
```

La ruta exacta se imprime como `CAPTURA_REAL`. Conserva la revisión de Git que produjo las imágenes.
