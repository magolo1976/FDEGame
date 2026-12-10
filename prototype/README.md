# FDE Game · El terminal de los ecos
Primera semana jugable. Siete fragmentos de una aventura 2D de exploración y práctica técnica. El piloto acaba con la pista del fragmento 008, sin implementar ni revelar su lección.

## Empezar
- Requisitos: Godot **4.3 .NET**, SDK **.NET 8**, Python 3.8+ con `venv` y Git 2.23+ accesibles desde PATH. Las herramientas no se instalan desde el juego. SQL del primer día usa SQLite local (ejecutable o módulo estándar de Python).
- Abre `prototype/project.godot` en Godot .NET; compila y ejecuta con F5. Explora con el ratón o con los botones enfocables con Tab. El anillo más luminoso marca el artefacto.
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

La pista siguiente exige evidencia; el día 7 no ofrece una solución guiada. El juego verifica las acciones y la presencia de una justificación, no evalúa automáticamente su significado. ECO está pregrabado con una voz sintética local y ofrece pistas escritas contextualizadas: no es aún un tutor conversacional, no escucha ni observa VS Code. El piloto no requiere cuentas, red ni modelos en tiempo de juego.

## Verificación
Ver [prueba del piloto](tools/PilotQA.md). Comprueba el recorrido completo en un perfil temporal, no en la partida real. Para capturas usa el modo gráfico del mismo test, que genera un PNG de cada escenario ejecutado en Godot.
