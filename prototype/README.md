# FDE Game — prototipo técnico Godot 4 .NET

**Estado:** primer prototipo de interfaz, sin recursos gráficos externos y sin integración de tutor IA ni VS Code. No es una misión educativa completa.

## Requisitos
- Godot **4.3 .NET** (versión con soporte C#, no la estándar).
- SDK de **.NET 8**.

## Ejecutar
1. Abrir la carpeta `prototype/` desde Godot .NET.
2. Esperar la importación y compilación del proyecto C#.
3. Ejecutar la escena principal con F6 o el proyecto con F5.
4. Pulsar «Examinar piedra negra» y leer la explicación de muestra.
5. Introducir `python --version` en la prueba de interfaz.
6. Consultar la pista hacia el segundo artefacto.

## Qué está implementado
- Escena y UI en Godot C#.
- Flujo lineal explorar → leer fragmento → responder → mostrar pista.
- Muestra de diálogo de ECO y contenido introductorio de la primera lección.
- Sin descargas ni dependencias de modelos externos.

## Qué NO está implementado
- Arte, movimiento, hotspots espaciales, audio o tutor conversacional.
- Integración con VS Code, pruebas reales del sistema, persistencia, permisos.
- Evaluación completa ni certificación de dominio.
- Misiones 2–7.

## Próximo paso
Sustituir UI textual por escenario ilustrado y hotspots; conectar un evaluador local que ejecute comprobaciones en un entorno aislado con permiso del jugador; incorporar lección completa y guardado. Validar versión de Godot/.NET en equipo antes de afirmar compatibilidad.
