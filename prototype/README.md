# FDE Game · Piloto de siete días

**Disponible:** prólogo y día 1, «La piedra de diagnóstico». Los días 2–7 están diseñados, no implementados. El arte del prólogo todavía es provisional.

## Jugar al día 1

1. Abre `prototype/project.godot` con **Godot 4.3 .NET** y el **SDK de .NET 8**. Compila y ejecuta con F5.
2. Explora el cráter, inspecciona la piedra y abre la lección de ECO.
3. En el laboratorio, pulsa **Ejecutar comprobaciones locales de solo lectura**. El juego ejecuta comandos predefinidos sin shell; no acepta comandos escritos por el jugador, no instala herramientas y no necesita red ni credenciales.
4. Clasifica los tres resultados y deja una conclusión propia. Un programa que falta o falla también es un diagnóstico válido si lo identificas.
5. Se guarda `diagnostics/README.md` en la carpeta local de datos del juego. La pista del fragmento 002 se abre después, sin revelar su lección. No incluyas secretos en la bitácora.

### Qué comprueba

- C#/.NET: SDK disponibles mediante `dotnet --list-sdks`. No compila proyectos del jugador.
- Python: versión del intérprete Python 3, con alternativas para Windows y Linux.
- SQL: ejecuta un SELECT en SQLite **en memoria**, con el ejecutable local o el módulo estándar de Python. No consulta ninguna base de datos del usuario ni prueba un servidor remoto.
- Si no se encuentra el ejecutable en PATH, no se presupone que esté desinstalado. La verificación comprueba la clasificación de las salidas; **no** evalúa automáticamente el contenido de la explicación escrita.

## Prueba de regresión

Tras compilar, lanza desde la carpeta `prototype`, con un directorio de datos de Godot nuevo y separado, y con `FDE_TEST_ISOLATED=1`:

```sh
FDE_TEST_ISOLATED=1 XDG_DATA_HOME="$(mktemp -d)" godot --headless --path . --script res://tools/Smoke.gd
```

Por defecto espera disponibilidad de .NET, Python y SQLite (nativo o incluido en Python). En laboratorios con otras condiciones usa `FDE_EXPECT_STATES` con tres números separados por comas: 1 operativo, 2 no localizado, 3 incompleto, 4 fallo. No ejecutes la prueba con tu partida normal. Para capturar el laboratorio real, usa una pantalla gráfica, omite `--headless` y añade `-- --capture`.

El tutor hablado, la revisión de la explicación por ECO y la integración con VS Code están pendientes. La validación curricular y la expansión se harán sobre el piloto de siete días.
