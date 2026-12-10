# Capturas reales del videojuego

**Política:** cada fase visual se acompaña de una captura obtenida de la ejecución real del proyecto. No se admiten renders conceptuales, imágenes generadas, mockups ni escenas reconstruidas manualmente presentadas como capturas.

## Generar captura

1. Instala Godot 4.3 **.NET** y el SDK .NET 8.
2. Abre `prototype/project.godot` con Godot y compila el proyecto C#.
3. Ejecuta el juego y verifica que carga sin errores.
4. Desde una terminal con pantalla gráfica activa, en la raíz del repositorio:

```bash
godot --path prototype --script res://tools/Capture.gd
```

En Windows puede ser necesario utilizar la ruta completa a `Godot_v4.3-stable_mono_win64.exe`.

El script abre **Main.tscn**, espera tres fotogramas y guarda un PNG del viewport en la ruta indicada por `CAPTURA_REAL` (carpeta de datos de usuario de Godot). No usa generación de imágenes.

**Alternativa:** ejecuta la escena con F5 y haz una captura de la ventana del juego. Comprueba que se vea el estado y la versión de la fase.

## Publicación y verificación

- Copia el PNG real a `docs/capturas/fase-05.png` y súbelo a GitHub.
- Registra el commit y versión exactos del código que produjo la imagen.
- Si no se ha podido ejecutar Godot, **no publiques** una captura falsa; informa que está pendiente.
- En fases posteriores, añade una captura real por cada hito visual.

## Estado

El script está preparado, pero todavía **no se ha ejecutado** en este entorno. No hay captura real disponible aún.
