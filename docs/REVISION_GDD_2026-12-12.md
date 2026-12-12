# Revisión de GDD, biblia temporal y piloto (12-12-2026)

**Estado:** revisión de diseño y auditoría parcial de repositorio. No equivale a compilación ni aceptación de las siete misiones.

## Dictamen

**Adoptar la dirección de la nueva biblia narrativa como propuesta v0.2**, conservando el currículo y el modelo de evidencias del GDD v0.1. La historia de cápsulas dispersadas por la nebulosa da una razón interna para recuperar conocimiento en distintas épocas. El tono de aventura cómica con melancolía y el uso de objetos cotidianos como anclas encajan con point-and-click. No reemplazar el GDD anterior sin reconciliar sus sistemas técnicos y criterios de aceptación.

### Decisiones que conviene fijar
1. El personaje pierde conocimiento profesional, no identidad personal. ECO lanzó los respaldos antes del accidente.
2. Una unidad curricular por día, un ancla principal por misión y una pista al siguiente objeto solo tras verificar dominio.
3. Los viajes progresan hacia el presente con retorno a escenarios anteriores. La práctica se realiza en una réplica aislada, no altera la historia.
4. ECO explica, orienta y puede equivocarse: **la aprobación depende de verificadores y evidencias**, no de una afirmación del tutor.
5. Lecciones versionadas, persistentes y revisables. Una generación automática no constituye material docente aprobado.
6. Cursos, lecturas y LinkedIn ocurren fuera del juego; la aplicación registra evidencias con grado de confianza (declarada, aportada, verificable, revisada). Un check no acredita aprendizaje.
7. La evidencia de laboratorio debe distinguir simulación, ejecución real, revisión humana y evaluación de caso nuevo.
8. No castigar errores ni imponer cronómetros; ofrecer pistas graduadas y recuperación.

### Problemas que hay que resolver antes de declarar «implementado»
- **Diferencia entre fichas y archivos:** `capitulo01.json` declara fondos `prototype/art/day001.svg` a `day007.svg` como implementados. En la comprobación puntual de GitHub, `day001.svg` y `day002.svg` no estaban disponibles en esas rutas. Auditar los siete y corregir fichas o rutas; no inventar capturas.
- **Documentación desalineada:** el guion cargado es v0.2, mientras el repositorio consultado contenía `docs/GUION_SEMANA_01.md` v0.1. Integrar el parche tras revisar el estado real y sin sobrescribir avances.
- **Regla de sitio único:** días 001 y 006 comparten borde del cráter. Propuesta: día 006 en plataforma de baliza al otro lado del cráter, actualizando también pista del 005.
- **Criterio de avance:** separar progreso narrativo de dominio acreditado. La prueba interactiva de muestra no puede desbloquear el currículo real.
- **Escala:** 588 fondos exclusivos serían costosos. El capítulo 2 demuestra una alternativa de 2 bases + 1 fondo singular para 7 días; probar calidad y variación antes de adoptar una cifra global.
- **Consistencia:** el capítulo 2 marca una discrepancia en la familia de juego del módulo 010. Elegir familia según mecánica real y dejar constancia de la corrección.
- **Datos sensibles:** no ejecutar comandos arbitrarios del LLM ni exponer credenciales o rutas privadas en evidencias. El laboratorio necesita aislamiento, consentimiento, límites y redacción de logs.
- **Capturas reales:** generar PNG únicamente de una ejecución real de Godot, con versión/commit. Sin ejecución verificada, indicar «captura pendiente».

## Modelo técnico recomendado

`RoadmapModule` (objetivo fuente inmutable + versión) → `MissionSpec` (época, estancia, ancla, mecánica, escenas, pistas) → `LessonRevision` (texto, fuentes, estado editorial) → `Assessment` (casos y verificadores) → `EvidenceRecord` (procedencia, fuerza, timestamp, artefactos) → `UnlockDecision` (reglas y justificación).

La interfaz Godot debe leer las misiones desde datos validados; no codificar las 588 historias en un único `Main.cs`. El evaluador de laboratorio debe ser un componente independiente, de permisos mínimos, con pruebas deterministas. ECO consulta resultados pero no los fabrica.

## Secuencia de implementación propuesta
1. Integrar y validar las fichas de capítulos 1 y 2 con sus referencias, sin modificar los objetivos del roadmap.
2. Crear validador automático de esquema, IDs consecutivos, pistas, archivos de arte/audio y estados declarados.
3. Separar `Main.cs` en navegación, diálogo, inventario, misión, progreso, lección y laboratorio.
4. Asegurar pruebas de misión 001–007 y revisión de evidencias; publicar captura real de cada fase tras ejecutar Godot.
5. Prototipar el capítulo 2 con fondos reutilizables y una mecánica distinta por módulo, medir tiempo y coste de producción.
6. Reconciliar biblia narrativa y GDD en una versión 0.2 tras resolver las decisiones abiertas.

## Fuentes de esta revisión

- Archivos entregados el 12-12-2026: `FDE Game — Biblia de la historia.md`, `GUION_SEMANA_01.md` v0.2, `capitulo01.json`, `fde_dias_c02.json` y `FDEGame_actualizacion_7_dias.patch`.
- Repositorio `magolo1976/FDEGame`: `docs/GDD.md` v0.1, `docs/GUION_SEMANA_01.md` v0.1, `prototype/Main.cs` y comprobación puntual de rutas de arte.
- Los estados «implementado» presentes en los JSON son declaraciones de los archivos recibidos, **no** verificaciones de ejecución.
