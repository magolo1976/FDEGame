# FDE Game · El terminal de los ecos
Primera semana jugable. Siete fragmentos de una aventura 2D de exploración y práctica técnica. El piloto acaba con la pista del fragmento 008, sin implementar ni revelar su lección.

## Empezar
- Requisitos: Godot **4.3 .NET**, SDK **.NET 8**, Python 3.8+ con `venv` y Git 2.23+ accesibles desde PATH. Las herramientas no se instalan desde el juego. SQL del primer día usa SQLite local (ejecutable o módulo estándar de Python).
- Abre `prototype/project.godot` en Godot .NET; compila y ejecuta con F5. Explora con el ratón o con los botones enfocables con Tab. Inspecciona la escena, recoge una pieza, selecciónala en el inventario y decide dónde usarla. Pulsar el artefacto sin completar esa interacción no abre la lección.
- Cada fragmento tiene un fondo original, una lección en texto y un resumen hablado por ECO que puedes escuchar o detener. Los subtítulos completos de la narración se conservan en `audio/dayNN.txt`. Los laboratorios muestran las acciones disponibles con `help`, `ayuda` o las indicadas en pantalla.
- Las prácticas escriben solo en la carpeta privada de la partida. Puedes abrirla desde el juego, revisar archivos con tu editor habitual y conservar las bitácoras. Reiniciar crea una partida nueva, sin borrar las anteriores. No pruebes con claves ni con proyectos reales.
- El terminal de juego no es una shell general. Las acciones disponibles se limitan a la práctica prevista; Git trabaja en repositorios locales aislados, Python usa scripts de laboratorio y las variables sensibles del día 5 son ficticias.

| Día | Escenario y práctica | Evidencia verificable |
| --- | --- | --- |
| 1 | Piedra de diagnóstico: SDK .NET, consulta SQLite en memoria y Python | Observaciones reales y bitácora del inventario |
| 2 | Raíces: localizar telemetría y diagnosticar su bloqueo en el laboratorio | Ruta absoluta, relativa y bitácora |
| 3 | Cámara: crear y verificar dos entornos virtuales Python | Ejecuciones aisladas y comparación reproducible |
| 4 | Registro: cambios pequeños, diferencia e historial Git; recuperación segura | Historial, diferencia y recuperación local |
| 5 | Vasija: configuración, secreto ficticio y rotación | Ejemplo público, exclusión y arranque verificados |
| 6 | Núcleo: ensamblar y repetir el diagnóstico en otro espacio limpio | Repositorio y registro de reproducción |
| 7 | Puerta: recuperar un entorno dañado, verificarlo y justificarlo | Fallo inicial, reparación, pruebas, registro y conclusión |

La pista siguiente exige resolver el problema del escenario, ejecutar la práctica, resolver dos casos distintos de aplicación del mismo concepto y guardar la bitácora. Hay tres casos por día; una respuesta errónea da retroalimentación, cambia el caso y no acredita nada. Tras completar la misión, el escenario cambia de estado y muestra el subsistema recuperado. El día 7 no ofrece una solución guiada.

La validación de los casos es objetiva, pero una explicación libre archivada en la bitácora no se evalúa automáticamente. El criterio del piloto no acredita por sí solo dominio profesional. La partida anterior se conserva: esta edición abre una partida separada para que los requisitos nuevos no queden aprobados por un guardado antiguo.

Tras el día 7 se abre **Preparar portfolio y LinkedIn**. Los borradores ES/EN y el guion para una demo se editan y guardan localmente, sin copiar la bitácora privada ni publicar nada. Si ya publicaste por tu cuenta, puedes registrar un enlace; solo se verifica su formato. ECO está pregrabado con una voz sintética local y ofrece pistas escritas contextualizadas: no es aún un tutor conversacional, no escucha ni observa VS Code. El piloto no requiere cuentas, red ni modelos en tiempo de juego.

## Verificación
Ver [prueba del piloto](tools/PilotQA.md). Comprueba el recorrido completo en un perfil temporal, no en la partida real. Para capturas usa el modo gráfico del mismo test, que genera un PNG de cada escenario ejecutado en Godot.

## Adaptación narrativa v0.2 (12-12-2026)

Los **siete días** conservan sus laboratorios y pruebas existentes; ahora la presentación obtiene el nombre curricular, estancia, objeto-ancla y pista siguiente de `data/chapter01.json` mediante `ChapterOneCatalog.cs`. El prólogo explica las cápsulas temporales de ECO y la pérdida del oficio, no de la identidad. El día 006 se ubica en la plataforma de baliza al otro lado del cráter, evitando repetir la estancia del día 001.

La historia no ejecuta acciones sobre la época real: las prácticas permanecen en el laboratorio privado de la partida. ECO no certifica por sí solo el dominio; los resultados deterministas y las bitácoras deben revisarse conforme al GDD. El nuevo catálogo describe la narrativa, no sustituye los verificadores existentes.

**Limitaciones:** no se han regenerado los fondos SVG ni las voces grabadas, por lo que algunos elementos visuales o audios pueden conservar el guion anterior. Las rutas de recursos reales usan `day01.svg` a `day07.svg` (dos dígitos), no `day001.svg`. No se ha compilado ni ejecutado Godot en esta sesión; **no existe captura real nueva verificada**. El alcance del capítulo 2 sigue fuera de este piloto.
