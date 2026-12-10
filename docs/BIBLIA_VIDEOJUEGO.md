# FDE Game — Biblia narrativa y de diseño (v0.1)

**Estado:** borrador de preproducción, 10 de diciembre de 2026. **Repositorio:** magolo1976/FDEGame. **Fuentes:** decisiones de diseño de las conversaciones del proyecto y [Masterplan FDE AI native](https://app.notion.com/p/419547bdb8d1815f86a0f4ab4eb4aaa8). Los nombres propios y giros argumentales siguientes son propuestas, no decisiones cerradas.

## 1. Visión

Aventura narrativa original de ciencia ficción y viajes temporales, de exploración **point-and-click** con rompecabezas, personajes, objetos y diálogos. Enseña de forma rigurosa los **588 módulos en 84 ciclos** del itinerario FDE/AI Native, mediante clases completas, práctica real en código y pruebas de dominio. La historia y el proyecto técnico son una sola progresión: reconstruir el cerebro de una nave averiada hasta obtener un núcleo instalable como **plataforma inteligente para organizaciones**.

**Promesa al jugador:** «Recupera lo que sabes, descubre quién rompió el tiempo y reconstruye una inteligencia capaz de coordinar un mundo».

**No es:** un simple visor de vídeos con recompensas, un simulador de Consultora IA, un mundo abierto, ni una promesa de desarrollar un modelo fundacional frontera desde cero.

## 2. Premisa y reglas del universo

Año aproximado **2180**. Un especialista FDE viaja en una nave de investigación que alberga un cerebro operativo distribuido y subsistemas de navegación, seguridad, ingeniería, comunicaciones y logística. Una anomalía espacio-temporal destruye la nave y proyecta al protagonista a una Tierra prehistórica. Sobrevive un terminal dañado que permite leer y registrar fragmentos, pero el protagonista ha perdido sus conocimientos técnicos.

La memoria quedó dividida en **588 fragmentos**, alojados en objetos de diferentes épocas: piedras, árboles, cerámicas, mecanismos, libros, dispositivos, etc. Cada objeto contiene **solo** su lección, una referencia al fragmento anterior y una pista hacia el siguiente. El jugador **no recibe por adelantado** el contenido del siguiente fragmento. La cadena de pistas ordena la aventura y preserva los prerrequisitos educativos.

**Reglas narrativas:**
- Los objetos son anclas temporales; no todos sus propietarios conocen su naturaleza.
- El terminal traduce la memoria encontrada a un entorno didáctico comprensible.
- La anomalía ha alterado algunos recuerdos y hechos; el jugador debe contrastar fuentes. La causa y el antagonista se revelarán gradualmente.
- La reconstrucción técnica avanza de forma acumulativa: nada se arregla solo por encontrar un objeto.
- Los viajes temporales deben obedecer límites consistentes que definiremos en el GDD: energía, destinos, consecuencias y acceso a épocas.

## 3. Estructura dramática global (propuesta)

**Acto I — Supervivencia y señales (módulos iniciales).** Despertar prehistórico, terminal incompleto, primera pista, primeras herramientas, supervivencia, observación de anomalías. Se establece la mecánica de aprender → construir → verificar → continuar.

**Acto II — El archivo disperso.** Distintas civilizaciones, artefactos con pistas y problemas locales. Se recuperan lenguajes, datos, interfaces, APIs y primeros componentes de la memoria operativa.

**Acto III — Voces en la red.** La nave recupera capacidades de búsqueda, modelos y coordinación. Se descubren memorias contradictorias; el jugador aprende a evaluar evidencia, construir RAG y experimentar con modelos.

**Acto IV — La organización imposible.** Agentes, conectores, permisos y operaciones entre subsistemas. La trama enfrenta decisiones con efectos sobre personas y organizaciones de cada época. Los controles humanos son parte del conflicto.

**Acto V — El precio de la autonomía.** Despliegue, evaluación, observabilidad, recuperación, seguridad y simulación de decisiones. Una solución técnicamente brillante puede causar daños si no está gobernada.

**Acto VI — Reconstrucción y elección.** Integración final, pruebas de extremo a extremo, recuperación de la nave, explicación de la anomalía y prueba externa: adaptar el cerebro a una organización real. El desenlace depende de evidencia de funcionamiento y decisiones narrativas, no de puntos arbitrarios.

**Importante:** estos actos no asignan todavía rangos exactos de módulos; se fijarán después de mapear los 588 objetivos y sus prerrequisitos.

## 4. Personajes (propuestas)

- **Protagonista:** especialista FDE competente antes del accidente, ahora amnésico; aprende de nuevo sin dejar de tomar decisiones.
- **ECO:** interfaz superviviente de la nave; tutor falible y progresivamente reparable, capaz de explicar pero no de resolver automáticamente los ejercicios del jugador.
- **Los Testigos:** personajes históricos originales, con objetivos propios, que convierten la teoría en problemas humanos y materiales.
- **La Disonancia:** patrón de recuerdos incompatibles y alteraciones temporales; misterio principal, no villano confirmado.
- **La Tripulación Ausente:** voces y rastros que plantean si la destrucción fue accidente, sabotaje o una consecuencia del propio cerebro operativo.

## 5. Bucle de una misión

1. Seguir la pista heredada y explorar un escenario controlado.
2. Resolver una interacción narrativa para localizar el objeto-ancla.
3. Extraer el fragmento y recibir una **lección completa**, con conceptos, ejemplos, límites y comprobaciones.
4. Practicar mediante ejercicios graduales, incluyendo **código real en VS Code** cuando el módulo lo requiera.
5. Aplicar el conocimiento en un problema de aventura y en un componente del proyecto acumulativo.
6. Presentar evidencia verificable: pruebas, ejecución, explicación y revisión adaptativa. Si falla, recibir feedback y ejercicios de recuperación.
7. Consolidar el aprendizaje y obtener **solo la pista del siguiente objeto**.

No se desbloquea una misión por ver una explicación ni por copiar una solución. El tutor puede revisar código **solo con permiso**, preferentemente con acceso limitado de lectura. El historial de dominio y las repeticiones espaciadas se gestionarán en el sistema educativo.

## 6. Dos capas de producto, un solo núcleo

**Dentro del juego:** los sistemas de la nave son clientes simulados del núcleo técnico: comunicaciones, navegación, ingeniería, inventario, seguridad.

**Fuera del juego:** el mismo núcleo admite adaptadores empresariales para documentación, correo, APIs, CRM/ERP, bases de datos y procesos; cada integración requiere credenciales gestionadas de forma segura, límites, permisos y consentimiento.

**Capacidades objetivo del núcleo:** catálogo de conectores y herramientas propias; recuperación de información y procedencia; grafo/modelo vivo de organización; memoria versionada; modelos locales y externos intercambiables; planificación y coordinación; simulación de escenarios con incertidumbre; aprobación de acciones; auditoría, evaluación, observabilidad, despliegue y recuperación.

**Diferenciación frente a Consultora IA:** Consultora IA coordina agentes para desarrollar software; FDE Game construye una plataforma de coordinación de **procesos organizativos generales**. Se pueden estudiar componentes reutilizables, pero no duplicar el producto ni asumir que las funciones de Consultora ya están completas.

## 7. Arquitectura educativa y trazabilidad

El roadmap es la **fuente de verdad** del orden de los 588 módulos. Cada módulo tendrá una ficha:
- ID, ciclo, objetivo exacto y prerrequisitos;
- objeto, época, escena, personajes, pista anterior y siguiente;
- lección completa, materiales y ejemplos;
- ejercicio guiado, ejercicio independiente y reto narrativo;
- incremento técnico del cerebro de la nave;
- evidencia, criterios de evaluación, recuperación y retención.

Se necesita una matriz 588 × (lección, práctica, evaluación, escena, artefacto, componente, evidencia). **Aún no se ha verificado individualmente toda la matriz**; no inventar los temas de los siete primeros módulos. El CSV de referencias del roadmap está identificado en la biblioteca del usuario y se deberá cotejar con el masterplan antes de redactar misiones concretas.

## 8. Diseño de experiencia

- Point-and-click moderno: escenarios dibujados de alta calidad, hotspots legibles, inventario acotado, diálogos ramificados con consecuencias comprensibles.
- Ritmo por misión: historia breve → descubrimiento → enseñanza → práctica real → desenlace narrativo → pista.
- Accesibilidad: subtítulos, controles de teclado, escalado, contraste, pistas progresivas y guardado automático.
- Evitar callejones sin salida, combinaciones arbitrarias de objetos y repetición artificial para alargar duración.
- La estética y el tono serán originales; las referencias a aventuras clásicas y series de viajes temporales describen el género, no autorizan copiar personajes ni diseños.

## 9. Alcance del primer vertical slice

**Primera semana: siete misiones consecutivas**, basadas exactamente en los módulos 1–7 del roadmap una vez contrastados. Una localización inicial y sus transiciones, terminal funcional, inventario, diálogos, siete lecciones, prácticas, evaluaciones y primer incremento real del núcleo.

**Criterios de aceptación:**
- Las siete misiones pueden jugarse en orden sin saltarse los aprendizajes.
- Cada una tiene lección completa, práctica independiente, evaluación y evidencia persistida.
- El código escrito por el jugador produce un efecto observable y verificable en el mundo.
- El jugador puede fallar y recuperarse sin bloquear la historia permanentemente.
- El terminal no revela por adelantado los módulos futuros.
- Existe una prueba automática del progreso y una revisión manual de narrativa, accesibilidad y pedagogía.

## 10. Riesgos y decisiones abiertas

1. **Escala:** 588 misiones de calidad requieren producción de contenido, arte y QA sostenidos; automatizar borradores sin automatizar la aceptación.
2. **Duración:** 840 horas del roadmap no incluyen necesariamente toda la exploración narrativa; controlar sobrecarga.
3. **Motor y tecnología:** decidir tras prototipo comparativo (por ejemplo Godot vs web), sin comprometer antes de probar integración con VS Code y evaluación local.
4. **Viajes temporales:** definir causalidad, reglas de retorno y coherencia de pistas.
5. **Modelo empresarial:** elegir primer caso de uso concreto, con métricas de fiabilidad, costes, seguridad y mejora frente a un baseline.
6. **Mercado 2028:** no afirmar liderazgo mundial sin evaluación competitiva y evidencia externa.
7. **Privacidad:** ninguna acción empresarial sensible, envío de correos o cambio de sistemas sin autorización adecuada.

## 11. Siguientes entregables

1. **Matriz de trazabilidad real de los 588 módulos** a partir del CSV y el masterplan.
2. **GDD v0.1** con sistemas, UI, puzzles, arquitectura y criterios de prueba.
3. **Guion de los siete primeros módulos** después de verificar sus objetivos exactos.
4. **Storyboard del prólogo** y prototipo navegable mínimo.
5. **Especificación del núcleo organizativo** y primer caso de uso demostrable.

**Definición de terminado de esta biblia v0.1:** visión, premisa, reglas, estructura narrativa, mecánicas de aprendizaje, proyecto acumulativo, alcance del piloto y riesgos documentados. **No equivale a GDD final ni a guion de 588 misiones aprobado.**
