# QA del piloto FDE Game

Prueba de integración desde el prólogo hasta la conclusión del día 7. Usa las pantallas, botones y el terminal del juego. Comprueba exploración, inventario, uso de objetos, cambios del mundo, variantes de dominio, evidencias, guardado, orden de desbloqueo, errores recuperables y el límite de la semana. Al final valida la revisión y exportación local bilingüe, sin publicar ni verificar publicaciones de LinkedIn. El enlace de prueba es ficticio. No modifica la partida normal.

## Requisitos
- Godot 4.3 .NET, SDK .NET 8, Python 3 con `venv` disponible y Git.
- Los comandos `dotnet`, `python3` y `git` deben estar disponibles en el `PATH` de Godot. Usa un perfil nuevo.
- En Linux, tras compilar el proyecto C#, desde `prototype`:

```sh
profile_dir="$(mktemp -d)"
FDE_TEST_ISOLATED=1 XDG_DATA_HOME="$profile_dir" godot --headless --path . --script res://tools/PilotQA.gd
```

Para capturar cada escenario **renderizado por Godot**, usa una pantalla gráfica, omite `--headless` y añade `-- --capture`:

```sh
profile_dir="$(mktemp -d)"
FDE_TEST_ISOLATED=1 XDG_DATA_HOME="$profile_dir" godot --path . --script res://tools/PilotQA.gd -- --capture
```

Los PNG quedan bajo `user://fde-week/day01.png` a `day07.png` dentro de ese perfil aislado. Añade `--capture-restored` tras `--capture` para guardar también las siete vistas restauradas. Usa otro directorio de datos nuevo en cada ejecución. No edites la partida mientras corre la prueba.
