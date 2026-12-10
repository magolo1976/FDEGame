# FDE Game — Game Design Document (GDD) v0.1

**Fecha:** 2026-12-10 · **Estado:** propuesta de preproducción, pendiente de validación.  
**Documentos relacionados:** [Biblia narrativa](BIBLIA_VIDEOJUEGO.md) · [Masterplan FDE AI Native](https://app.notion.com/p/419547bdb8d1815f86a0f4ab4eb4aaa8).

## 1. Objetivo del producto

Convertir el itinerario de **588 módulos / 84 ciclos / 840 horas estimadas** en una aventura gráfica narrativa, de exploración limitada y alta calidad pedagógica. Cada módulo conserva sus objetivos reales y se asocia a un fragmento de memoria, una lección, una práctica, una aplicación narrativa, una evidencia de dominio y una pista al siguiente artefacto. El progreso también incrementa un **núcleo técnico reutilizable**, destinado a reconstruir la inteligencia operativa de la nave y, finalmente, a integrarse en procesos empresariales.

**Prioridad en caso de conflicto:** fidelidad al temario y comprensión > accesibilidad y seguridad > coherencia narrativa > efectos visuales.

## 2. Público y experiencia

Jugador principal: profesional de desarrollo con experiencia en C#/.NET y bases de datos, que desea alcanzar competencias FDE/AI Native y practicar inglés profesional. Experiencia individual, guardado persistente, ritmo flexible, sesiones de estudio principalmente habladas y práctica real en el ordenador.

**Género:** aventura gráfica point-and-click 2D/2.5D con escenas estáticas o ligeramente animadas, navegación por hotspots, inventario pequeño y diálogos; no mundo abierto ni combate. Las referencias a aventuras clásicas y ficción de viajes temporales son inspiraciones de género, no contenido para copiar.

**Sesión típica:** breve recapitulación opcional del día anterior (sin examen automático) → exploración/pista → hallazgo del artefacto → explicación oral continua con ejemplos → comprobaciones conceptuales graduales → reto práctico real → verificación → desenlace y pista siguiente. El orden de exploración y explicación podrá ajustarse cuando la trama lo requiera, pero no se omitirá ningún objetivo.

## 3. Bucle jugable y estados

`LOCKED` → `CLUE_AVAILABLE` → `SEARCHING` → `ARTIFACT_FOUND` → `LESSON` → `CONCEPT_CHECK` → `PRACTICE` → `REVIEW` → `MASTERED` → `NEXT_CLUE`.

- `LOCKED`: solo el primer artefacto se conoce inicialmente.
- `CLUE_AVAILABLE`: el artefacto previo revela **solo** indicaciones para localizar el siguiente; nunca anticipa su lección.
- `SEARCHING`: exploración breve, diálogos y pistas; ninguna combinación arbitraria que bloquee el aprendizaje.
- `ARTIFACT_FOUND`: se libera únicamente la lección de este artefacto.
- `LESSON`: tutor explica, muestra ejemplos y responde a interrupciones; el usuario puede pedir repetir.
- `CONCEPT_CHECK`: preguntas orales breves, distribuidas durante el aprendizaje, con feedback. No se avanza si hay confusión, salvo instrucción expresa del jugador para saltar ese concepto; ese salto queda marcado como pendiente, no como dominio.
- `PRACTICE`: ejercicio independiente y caso real del proyecto acumulativo.
- `REVIEW`: pruebas automáticas donde proceda, explicación del jugador, revisión de resultados y corrección.
- `MASTERED`: solo cuando hay evidencia suficiente de comprensión y aplicación; el jugador puede repetir.
- `NEXT_CLUE`: pista al objeto siguiente, progreso guardado.

**Regla de no bloqueo:** un error no elimina vidas ni impide reintentar. El tutor da primero una pista suave, después orientación creciente y solo muestra solución si el usuario la solicita expresamente. Ver la solución no certifica dominio.

## 4. Tutor conversacional

**Comportamiento por defecto**
1. Explica de forma oral y fluida, sin esperar permiso entre cada frase o ejemplo.
2. El jugador puede interrumpir en cualquier momento (barge-in), hacer preguntas, pedir repetir o pedir ayuda con el código.
3. Insiste en los conceptos no comprendidos hasta demostrar dominio; una orden expresa de pasar de concepto permite continuar, pero registra el vacío y exige recuperación posterior para acreditar el módulo.
4. Mientras se programa, observa **solo** el proyecto y la actividad autorizados, interviene cuando hay errores significativos o se solicita ayuda, y deja tiempo de exploración autónoma.
5. En la sesión siguiente ofrece un **repaso teórico ligero**, sin examen salvo petición del jugador.
6. Puede impartir tramos en inglés y practicar explicación técnica oral según los objetivos del roadmap.
7. No afirma haber visto el IDE, ejecutado pruebas o revisado archivos sin tener una integración activa y permiso.

**Mecánica de ayuda:** pista contextual mínima → pregunta orientadora → ejemplo análogo → descomposición guiada → solución solicitada. Todas las ayudas quedan registradas para valorar autonomía, no para penalizar.

**Limitación técnica:** escucha con interrupción y observación del IDE requieren prototipos de latencia, consentimiento y acceso local; no se consideran implementados por este documento.

## 5. Evaluación y evidencia

Cada misión debe registrar: objetivo, respuestas conceptuales, errores corregidos, archivos o commits relevantes, pruebas ejecutadas, explicación propia del resultado, nivel de ayuda y evaluación del tutor. Evitar puntajes gamificados que sustituyan competencia.

**Criterio de dominio propuesto:** comprensión conceptual demostrada, ejercicio ejecutado, comportamiento verificable y explicación del porqué. Si la solución es copiada o se ha mostrado íntegra, exigir una variante independiente.

**Publicación profesional:** crear evidencias seleccionables para portfolio (README, demo, pruebas, métricas, capturas, decisiones técnicas); cualquier publicación en LinkedIn o repositorios públicos requiere autorización explícita y guardar el enlace real de publicación, nunca inventarlo.

## 6. Diseño narrativo sistémico

Cada artefacto contiene un identificador de fragmento, su lección, un enlace al fragmento anterior y una pista al siguiente. El sistema de juego almacena metadatos de navegación y dominio fuera de la ficción, pero no revela contenido futuro al jugador.

**Reglas temporales provisionales:** el terminal reconoce anclas; la transferencia entre épocas requiere que la pista haya sido descifrada y una ventana temporal disponible. El jugador no puede elegir cualquier fecha libremente. Cambios en el pasado afectan a escenas locales, pero no pueden borrar el registro de aprendizaje ni producir un bloqueo irreversible. La causa exacta de la anomalía permanece abierta hasta validar la historia.

**Variedad:** alternar época, tono, tipo de personaje, estructura de investigación, objeto y aplicación práctica. La variedad no debe alterar el orden educativo del roadmap.

## 7. Pantallas y navegación

- **Escena principal:** entorno histórico, personaje, hotspots visibles bajo demanda, inventario compacto y acceso al terminal.
- **Terminal recuperado:** lección actual, progreso por conceptos, ejemplos, cuaderno, acceso a archivos y pista anterior.
- **Tutor:** conversación por voz con subtítulos, botón para detener/repetir y alternativa textual.
- **Laboratorio:** instrucciones concretas para VS Code, comandos, resultados esperados, pruebas y evidencia.
- **Mapa temporal:** solo destinos desbloqueados y pistas conocidas; no spoilers.
- **Bitácora:** recuerdos recuperados, decisiones, competencias dominadas, artefactos, construcciones y enlaces a evidencias.
- **Configuración:** volumen, subtítulos, velocidad de voz, contraste, teclado, privacidad, permisos del IDE y exportación de progreso.

## 8. Arquitectura lógica propuesta (no implementación elegida)

```text
Game Client (escenas, inventario, diálogos)
  ├─ Narrative Engine (escenas, pistas, reglas temporales)
  ├─ Learning Engine (módulos, prerrequisitos, evaluación, repasos)
  ├─ Tutor Adapter (voz/texto, interrupciones, LLM sustituible)
  ├─ Lab Bridge (VS Code, archivos autorizados, tests, evidencias)
  ├─ Progress Store (versionado, guardado, exportación)
  └─ Ship/Enterprise Core (proyecto técnico acumulativo)
       ├─ Datos y memoria
       ├─ Conectores y herramientas
       ├─ Modelos y evaluación
       ├─ Orquestación de procesos
       ├─ Permisos y aprobaciones
       └─ Auditoría y despliegue
```

El **motor de juego** queda por decidir mediante una prueba comparativa pequeña (p. ej., Godot frente a interfaz web). El **núcleo empresarial** se construirá con herramientas apropiadas al temario, preferentemente C#/.NET para servicios e integración y Python para experimentación con IA; sin imponer microservicios prematuros. No construir desde cero criptografía, autenticación estándar ni bases de datos consolidadas.

## 9. Seguridad, privacidad y fiabilidad

- Acceso al IDE solo con permiso explícito, rutas delimitadas y posibilidad de revocación.
- Ningún comando destructivo, envío de correo, despliegue ni acción empresarial sin autorización adecuada.
- Separación entre datos ficticios del juego, ejercicios y datos reales del usuario.
- Guardado local recuperable, copia/exportación y migraciones de esquema.
- El tutor es falible: resultados importantes se contrastan con pruebas o revisión humana.
- El modelo de progreso registra también conceptos omitidos; no falsifica aprobaciones.

## 10. Primer corte vertical: siete misiones

**Dependencia bloqueante:** obtener la lista exacta y vigente de los módulos 1–7 desde la fuente de trazabilidad. El masterplan de Notion confirma 588 módulos y 84 ciclos, pero no sustituye el detalle de cada ficha. No asignar conceptos inventados.

| Misión | Estructura narrativa provisional | Aprendizaje | Entregable |
| --- | --- | --- | --- |
| 01 | Despertar en la prehistoria; encontrar la primera ancla | Módulo 001, pendiente de cotejo | Primera capacidad técnica verificable |
| 02 | Seguir pista hasta un objeto distinto | Módulo 002, pendiente | Incremento 002 |
| 03 | Un testigo presenta un problema local | Módulo 003, pendiente | Incremento 003 |
| 04 | Una anomalía altera la ruta conocida | Módulo 004, pendiente | Incremento 004 |
| 05 | Descubrir un recuerdo contradictorio | Módulo 005, pendiente | Incremento 005 |
| 06 | Integrar capacidades recuperadas | Módulo 006, pendiente | Incremento 006 |
| 07 | Resolver un conflicto y abrir el siguiente arco | Módulo 007, pendiente | Demostración integrada semanal |

**La ambientación concreta, los personajes y los objetos de cada misión son propuestas que deben ajustarse a los temas reales.** No es todavía un guion educativo.

## 11. Backlog de producción

**P0 — Verificación:** extraer 588 fichas y comprobar orden, horas, objetivos y prerrequisitos; validar fuentes de curso y no inventar títulos.  
**P1 — Guion:** prólogo, personajes, reglas temporales, siete episodios basados en las fichas exactas.  
**P2 — Prototipo técnico:** una escena navegable, un artefacto, tutor textual, lección real, práctica en IDE, evaluación, guardado y siguiente pista.  
**P3 — Prototipo oral:** interrupciones, latencia, repaso, pistas y permisos de observación del IDE.  
**P4 — Semana completa:** siete misiones con QA pedagógico, narrativo y funcional.  
**P5 — Escalado:** herramientas de autoría, control de versiones de contenido, pruebas de regresión, telemetría y producción por lotes.

## 12. Definición de terminado del GDD v0.1

Este documento define bucle, tutor, progresión, evaluación, UI, arquitectura conceptual, seguridad y primer corte. **No acredita** motor elegido, funcionamiento del tutor, revisión completa de 588 módulos, escenas jugables ni aprobación de los siete guiones. Próximo hito: matriz de trazabilidad y guion verificable de la primera semana.
