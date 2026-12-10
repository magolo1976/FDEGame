# FDE Game — Guion de la semana 1: «El terminal de los ecos» (v0.1)

**Fecha:** 2026-12-10 · **Estado:** propuesta narrativa y de misiones, pendiente de desarrollo didáctico y validación.  
**Fuente curricular:** `FDE_Study_Referencias_588.csv` (biblioteca del usuario, versión 2026-11-19), filas correspondientes a módulos 1–7, ciclo 1. **Los nombres de objetivos son literales de la fuente; las escenas y ejercicios son propuestas originales.**  
**Documentos:** [Biblia](BIBLIA_VIDEOJUEGO.md) · [GDD](GDD.md).

## Premisa del primer arco

La nave ha caído en una llanura prehistórica. El protagonista despierta junto a un terminal portátil dañado. No puede recordar cómo programarlo. Una voz incompleta, **ECO** (nombre provisional), consigue encender una única pantalla: «Para recuperar el enlace, primero debemos saber qué funciona». La primera ancla está incrustada en una piedra negra cerca del impacto. Cada ancla contiene **solo** su lección, una referencia anterior y una pista posterior. La pista se revela al demostrar el aprendizaje, no al encontrar el objeto.

**Restricción histórica:** la programación se realiza en el terminal superviviente, que contiene un entorno de trabajo reducido; los habitantes y objetos prehistóricos no conocen Python ni Git. Las tareas informáticas son acciones reales del jugador en su equipo, reflejadas en la ficción como reparaciones del terminal.

**Objetivo narrativo semanal:** estabilizar el terminal, registrar un diagnóstico fiable y recuperar una ruta temporal hacia el siguiente fragmento.  
**Objetivo técnico semanal:** un repositorio pequeño y reproducible de diagnóstico del entorno con instrucciones de instalación, configuración segura, pruebas y evidencia de recuperación.

## Prólogo — «El cielo roto»

- Cinemática breve: aproximación a la Tierra, anomalía luminosa, pérdida de telemetría y caída.
- Escena explorable: cráter, fuselaje, bosque, piedra ennegrecida, terminal sin señal.
- ECO emite frases entrecortadas; no puede dar respuestas sobre la nave o la anomalía.
- El jugador inspecciona el terminal y encuentra la primera piedra-ancla. La interacción abre la lección 1.
- El tutorial enseña mover cursor, inspeccionar, hablar, inventario, diario y abrir el laboratorio.
- **No** hay examen ni progreso académico ficticio en el prólogo.

## Misión 01 — «La piedra de diagnóstico»

**Objetivo exacto:** Diagnóstico de C#, SQL y Python.  
**Artefacto:** piedra vitrificada en el borde del cráter.  
**Situación:** ECO detecta tres subsistemas lógicos sin poder determinar cuáles responden.  
**Lección:** qué función cumple cada tecnología en el sistema, cómo comprobar versiones y disponibilidad, distinguir ausencia de instalación, error de ruta y error de ejecución.  
**Práctica:** ejecutar comprobaciones locales de C#/.NET, SQL (cliente o motor disponible) y Python; guardar comandos, salidas y conclusiones sin inventar resultados. Si una herramienta no existe, diagnosticarlo correctamente es un resultado válido.  
**Demostración:** explicar qué está operativo, qué falta y qué haría para corregirlo.  
**Construcción acumulativa:** `diagnostics/README.md` con inventario del entorno.  
**Cierre:** el terminal reconoce un patrón grabado en la piedra y muestra la pista de un segundo objeto enterrado bajo raíces próximas.  
**Riesgo pedagógico:** no confundir tener software instalado con dominar su lenguaje.

## Misión 02 — «Las raíces del camino»

**Objetivo exacto:** Terminal, procesos y rutas.  
**Artefacto:** madera fosilizada entre raíces.  
**Situación:** una señal del fuselaje aparece en una ubicación distinta de la que muestra el terminal.  
**Lección:** terminal y shell, directorio actual, rutas absolutas y relativas, navegación, listado, procesos y salida de comandos.  
**Práctica:** localizar un archivo de telemetría en una estructura de carpetas de laboratorio, identificar el proceso que lo bloquea y registrar el camino correcto.  
**Demostración:** repetir la localización desde otra carpeta sin instrucciones paso a paso.  
**Construcción:** script de inspección no destructivo y notas de diagnóstico.  
**Cierre:** una ruta hallada dentro del archivo apunta a un pequeño objeto metálico oculto en la cabina.

## Misión 03 — «La cámara aislada»

**Objetivo exacto:** Intérprete y entorno virtual.  
**Artefacto:** placa metálica de la cabina.  
**Situación:** una herramienta de reparación no se ejecuta por incompatibilidad de dependencias.  
**Lección:** intérprete de Python, versión, `venv`, activación, instalación de paquetes y aislamiento.  
**Práctica:** crear un entorno virtual, ejecutar un programa mínimo y demostrar que su entorno no depende de paquetes globales.  
**Demostración:** reconstruir el entorno en otra carpeta con instrucciones propias.  
**Construcción:** `tools/` y dependencias declaradas.  
**Cierre:** una secuencia en la placa señala una caja de registros atrapada en el fuselaje.

## Misión 04 — «El registro que retrocede»

**Objetivo exacto:** Git: cambios pequeños y recuperación.  
**Artefacto:** caja de registros con una superficie de vidrio oscuro.  
**Situación:** un cambio experimental hace fallar el diagnóstico; ECO no recuerda el estado anterior.  
**Lección:** repositorio, estado, diff, commit, historial, restauración segura, ramas como concepto sin exigir crear ramas de trabajo.  
**Práctica:** hacer cambios pequeños, registrar un commit, introducir un error controlado y recuperar el archivo sin perder trabajo ajeno.  
**Demostración:** explicar qué cambio produjo el fallo y mostrar el diff y la recuperación.  
**Construcción:** historial verificable del laboratorio.  
**Cierre:** un commit recuperado revela un mensaje que conduce a una vasija extraña en un refugio cercano.

## Misión 05 — «La vasija sellada»

**Objetivo exacto:** Configuración y secretos.  
**Artefacto:** vasija con un símbolo anómalo, depositada allí por una alteración temporal.  
**Situación:** el terminal contiene parámetros mezclados con información sensible y no puede operar con seguridad.  
**Lección:** configuración por entorno, variables de entorno, ejemplos de configuración, archivos ignorados, secretos, rotación y manejo de errores.  
**Práctica:** separar parámetros no sensibles de secretos simulados, crear `.env.example` sin valores reales y comprobar que el repositorio no incluye credenciales.  
**Demostración:** explicar por qué un secreto no debe ir al código ni a los logs.  
**Construcción:** configuración segura del laboratorio.  
**Cierre:** la vasija revela la ruta hacia un módulo de calibración del terminal.

## Misión 06 — «La prueba del núcleo»

**Objetivo exacto:** Laboratorio · Entorno reproducible y diagnóstico.  
**Artefacto:** módulo de calibración desprendido del terminal.  
**Situación:** los sistemas parecen funcionar por separado, pero ECO no puede reiniciarlos conjuntamente.  
**Lección aplicada:** integrar diagnóstico, terminal, entornos, Git y configuración.  
**Práctica:** preparar un repositorio de laboratorio que otro entorno pueda instalar y ejecutar siguiendo solo README, con comprobaciones de versión, manejo de fallos y sin secretos.  
**Demostración:** ejecución reproducible en un entorno limpio o simulación controlada documentada si no se dispone de segundo equipo.  
**Construcción:** primer subsistema recuperado: «Diagnóstico del terminal».  
**Cierre:** el módulo transmite una señal de calibración hacia la última ancla semanal.

## Misión 07 — «La puerta de los ecos»

**Objetivo exacto:** Evaluación y consolidación · Entorno reproducible y diagnóstico.  
**Artefacto:** disco de piedra y metal junto a una formación rocosa.  
**Situación:** una ventana temporal se abre durante pocos instantes; el terminal debe superar una autocomprobación.  
**Evaluación:** el jugador recibe un entorno deliberadamente incompleto con un problema nuevo; diagnostica, recupera, documenta y justifica sus decisiones sin solución guiada.  
**Evidencia:** ejecución, README, pruebas, historial Git, explicación oral y lista de límites conocidos.  
**Resultado de dominio:** el tutor valida cada competencia; los conceptos no demostrados se vuelven a practicar sin castigo narrativo.  
**Construcción:** versión 0.1 verificable del módulo de diagnóstico del cerebro de la nave.  
**Cierre narrativo:** el disco revela **solo** una pista hacia el artefacto 008, situado en una época diferente. La imagen se corta antes de mostrar su contenido. ECO detecta una señal contradictoria: el registro del accidente tiene una marca de tiempo imposible.

## Tutor y diálogo — muestra de tono (no lección completa)

**ECO:** «No sé qué nos queda, pero podemos medirlo. La memoria miente; un diagnóstico bien hecho, menos.»  
**Jugador:** «¿Qué es exactamente un entorno virtual?»  
**ECO:** «Un espacio aislado para las dependencias de este programa. Te lo explico con un ejemplo, y luego lo comprobarás en tu terminal.»  
**Jugador:** «No me sale.»  
**ECO:** «Primera pista: comprueba qué intérprete está ejecutando el comando. No cambies nada todavía.»  
**ECO al finalizar:** «Diagnóstico validado. La piedra no contiene la siguiente lección; solo nos muestra dónde buscar.»

## Reglas de aceptación de las siete misiones

1. Correspondencia 1:1 con los **siete objetivos curriculares exactos** de la fuente.
2. Lecciones completas aún por redactar; este guion **no sustituye** el material docente.
3. No se desbloquea la siguiente pista sin dominio; saltos explícitos de conceptos quedan pendientes y no se marcan aprobados.
4. El repaso del día siguiente es teórico y breve, sin examen automático.
5. Cada práctica produce un archivo, comando, prueba o explicación que pueda verificarse.
6. Los resultados del laboratorio son reales, nunca inventados por la historia.
7. Los artefactos solo revelan la pista posterior tras completar la misión.
8. Una persona puede terminar la semana sin conocimientos de viajes temporales, pero no sin haber practicado los conceptos técnicos.
9. El final semanal demuestra una capacidad real reutilizable en el núcleo de la nave.
10. Los textos, personajes y diseños son originales.

## Pendientes para pasar a producción

- Redactar las **siete lecciones completas**, ejercicios con soluciones de referencia separadas y rúbricas.
- Confirmar motor de juego (Godot 4 C# recomendado, sujeto a prueba de integración con tutor y VS Code).
- Definir implementación del tutor hablado, permisos y observación del IDE.
- Crear storyboard del prólogo y escenas jugables.
- Definir la primera versión del repositorio de laboratorio sin interferir con otros proyectos.
- Contrastar duración real de la primera semana con las 10 horas estimadas del ciclo (patrón 1–1–1–1–1–3–2).
