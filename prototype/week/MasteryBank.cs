using System;

internal sealed record MasteryChallenge(
    string Scenario, string Question, string[] Choices, int Correct, string Explain, string EvidenceLabel);

internal static class MasteryBank
{
    internal const int VariantCount = 3;

    // IDs are zero-based and stable within each day: persisted attempts can safely name the scenario.
    internal static MasteryChallenge Get(int day, int variant)
    {
        if (day < 1 || day > Days.Length)
            throw new ArgumentOutOfRangeException(nameof(day));
        if (variant < 0 || variant >= VariantCount)
            throw new ArgumentOutOfRangeException(nameof(variant));
        var entry = Days[day - 1][variant];
        return entry with { Choices = (string[])entry.Choices.Clone() };
    }

    private static readonly MasteryChallenge[][] Days =
    {
        new MasteryChallenge[]
        {
            new(
                "El portátil de rescate ejecuta una utilidad .NET publicada por otra persona. «dotnet --list-runtimes» muestra .NET 8; «dotnet --list-sdks» no lista nada. La nave necesita compilar el proyecto C# desde su código fuente.",
                "¿Qué concluyes y qué comprobación harías después?",
                new[] {
                    "Falta el runtime: reinstalarlo y repetir la utilidad publicada.",
                    "Si ejecuta una utilidad .NET 8, también puede compilar cualquier proyecto C#.",
                    "El runtime responde; falta un SDK detectable. Averiguar qué SDK pide el proyecto y verificarlo tras instalarlo o localizarlo.",
                    "El error demuestra que el archivo fuente C# está corrupto; abrirlo en el editor basta."
                }, 2,
                "Un runtime puede ejecutar un binario ya construido, pero no aporta el compilador ni el resto de herramientas del SDK. Una lista vacía significa que este dotnet no detecta un SDK: primero contrasta los requisitos, por ejemplo global.json si existe, y verifica de nuevo con la herramienta correcta. No diagnostiques el código fuente sin compilarlo.",
                "Separa runtime, SDK y compilación real"),
            new(
                "ECO ejecuta SELECT 42 en SQLite y obtiene 42. A continuación, la aplicación de inventario se queda esperando al contactar con un SQL Server remoto. No se ha recibido respuesta del servidor.",
                "¿Qué puedes afirmar y cómo aislarías el problema?",
                new[] {
                    "Solo está probado SQLite local. Revisar destino y accesibilidad y, si hay conexión, comprobar el acceso al SQL Server con el cliente adecuado.",
                    "SQL Server funciona porque SQLite ejecutó la misma palabra SELECT; revisar únicamente la interfaz.",
                    "La espera demuestra que la contraseña no es válida; no es necesario comprobar el destino.",
                    "El fallo remoto invalida el resultado local; cambiar el motor SQLite antes de revisar la red."
                }, 0,
                "SQLite ejecutó una consulta en su propio motor, no abrió una sesión con un servidor distinto. Un tiempo de espera tampoco demuestra un fallo de autenticación. Separar conectividad y acceso evita cambiar un componente que sí respondió.",
                "Distingue una consulta local de una conexión remota"),
            new(
                "El terminal del jugador muestra Python 3.12 al pedir la versión. Un trabajo programado imprime Python 3.10 y falla con un módulo ausente. El mismo archivo de código se usa en los dos casos.",
                "¿Qué evidencia necesitas antes de instalar el módulo?",
                new[] {
                    "La versión del editor de texto; determina qué Python ejecuta el servicio.",
                    "La extensión .py; si está presente, cualquier intérprete comparte los paquetes.",
                    "El resultado de instalar el módulo con pip en la terminal que ya funciona.",
                    "El ejecutable y el entorno del propio trabajo programado; comprobar allí si el módulo existe."
                }, 3,
                "Los dos contextos no usan necesariamente el mismo intérprete ni el mismo directorio de paquetes. Registrar sys.executable y la versión desde el propio trabajo permite repetir el diagnóstico, y solo entonces verificar o instalar en ese entorno concreto. Un pip de otra sesión puede no tener ningún efecto.",
                "Valida el intérprete en el contexto que falla")
        },
        new MasteryChallenge[]
        {
            new(
                "El terminal tiene como directorio actual /laboratorio/pruebas. El registro está en /laboratorio/estado/registro.txt. Una revisión exige abrirlo sin cambiar el directorio actual ni usar una ruta absoluta.",
                "¿Qué ruta usarías y por qué?",
                new[] {
                    "estado/registro.txt: el shell busca primero desde la raíz del proyecto.",
                    "../estado/registro.txt: sube de pruebas a laboratorio y baja a estado.",
                    "../../estado/registro.txt: cada barra del nombre obliga a subir otro nivel.",
                    "/laboratorio/estado/registro.txt: una ruta absoluta cuenta como relativa si pertenece al mismo proyecto."
                }, 1,
                "La base de resolución es /laboratorio/pruebas, no una raíz implícita de proyecto. Un solo .. lleva a /laboratorio. Dos niveles llevarían a /. La ruta absoluta también identifica el archivo, pero incumple la restricción del caso.",
                "Resuelve una ruta con el directorio actual como base"),
            new(
                "El directorio es el correcto y un catálogo muestra el archivo de calibración. Al abrirlo, el programa devuelve «archivo en uso». Dos aplicaciones tienen nombres parecidos; una registra actividad, la otra lleva horas abierta.",
                "¿Cuál es el siguiente paso más seguro?",
                new[] {
                    "Cerrar por nombre las dos aplicaciones, porque una de ellas debe tener el archivo.",
                    "Cambiar la extensión del archivo para que deje de estar ocupado.",
                    "Asumir que la aplicación más inactiva no puede mantener un descriptor abierto.",
                    "Correlacionar el archivo con su descriptor o proceso propietario y pedir un cierre normal solo al responsable."
                }, 3,
                "Existencia y posibilidad de apertura son comprobaciones distintas. Un proceso puede tener un archivo abierto sin consumir CPU. Identificar propietario y ruta antes de intervenir evita detener trabajo que no tiene relación con el problema.",
                "Diagnostica una apertura fallida sin detener procesos ajenos"),
            new(
                "Un informe se produce al ejecutar la herramienta desde /panel, pero falla al lanzarla desde /tmp. «datos/lectura.csv» existe en /panel y no en /tmp. El ejecutable utilizado es el mismo.",
                "¿Qué cambio hace repetible la ejecución sin duplicar datos?",
                new[] {
                    "Registrar el directorio actual; pasar una ruta de datos explícita o fijar el directorio de trabajo en el lanzador.",
                    "Renombrar el ejecutable; así el shell lo busca junto a datos/lectura.csv.",
                    "Añadir /tmp a PATH para que el programa encuentre cualquier archivo relativo.",
                    "Cambiar los permisos del CSV antes de verificar qué ruta intentó abrir."
                }, 0,
                "PATH localiza ejecutables; no convierte rutas relativas de archivos en rutas de proyecto. Una entrada con ruta explícita o un directorio de trabajo declarado elimina la dependencia de dónde se lanzó la herramienta. Verifica qué ruta resultante abrió.",
                "Evita depender del directorio de arranque")
        },
        new MasteryChallenge[]
        {
            new(
                "La prueba de calibración pasa en tu entorno virtual, pero un compañero no puede importar un paquete del proyecto después de crear otro venv. Compruebas que lo instalaste a mano hace días y no aparece en los requisitos.",
                "¿Qué cambio explica y resuelve la diferencia de forma reproducible?",
                new[] {
                    "Copiar tu carpeta .venv entera junto con el código para que no tenga que reconstruirla.",
                    "Permitir paquetes globales para que ambos entornos se comporten siempre igual.",
                    "Cambiar el nombre de la carpeta de su venv hasta que el import deje de fallar.",
                    "Declarar el paquete y su versión, reconstruir un entorno limpio con esa receta y repetir la prueba."
                }, 3,
                "Un entorno es un resultado local, no una receta transportable: sus ejecutables y rutas pueden llevar referencias a la máquina base. Declarar las dependencias permite recrearlo y comprobar que el éxito no depende de una instalación previa no documentada.",
                "Reconstruye dependencias desde una receta verificable"),
            new(
                "El indicador de la terminal muestra «(venv)», pero una tarea del editor usa /usr/bin/python y sus paquetes globales. En otra sesión, el mismo programa se lanza desde el ejecutable que hay dentro de .venv.",
                "¿Qué prueba identifica qué entorno se utilizó realmente?",
                new[] {
                    "El texto del prompt anterior, aunque la tarea no se ejecute en esa terminal.",
                    "Imprimir sys.executable y los prefijos desde la tarea exacta; configurar el intérprete de la tarea de forma explícita.",
                    "Identificar el entorno por el título de la ventana del editor.",
                    "Borrar el nombre del venv en el prompt y repetir la tarea sin comprobar el intérprete."
                }, 1,
                "Activar un venv afecta a la sesión donde se modifica PATH; no prueba qué hará un lanzador distinto. Sys.executable muestra el intérprete efectivo y sys.prefix frente a sys.base_prefix ayuda a verificar el entorno virtual del proceso que ejecuta la tarea.",
                "Verifica el intérprete efectivo, no la apariencia de la terminal"),
            new(
                "Un venv nuevo permite importar una librería que nunca instalaste ahí. En pyvenv.cfg figura «include-system-site-packages = true» y la instalación base sí tiene esa librería.",
                "¿Cómo compruebas que el proyecto no depende accidentalmente de la librería global?",
                new[] {
                    "Si sys.prefix es distinto, la librería global nunca pudo intervenir.",
                    "Eliminar la librería global de todos los equipos antes de volver a probar.",
                    "Crear un entorno limpio sin herencia, instalar solo dependencias declaradas y repetir importación y pruebas.",
                    "Confirmar que Python muestra la misma versión en ambos entornos y darlo por aislado."
                }, 2,
                "Un prefijo virtual marca un entorno, pero puede coexistir con la opción de heredar paquetes globales. Lo importante es probar el proyecto en un entorno limpio con solo su receta declarada. No modifiques instalaciones que otros proyectos puedan necesitar.",
                "Detecta paquetes heredados que enmascaran requisitos")
        },
        new MasteryChallenge[]
        {
            new(
                "Acabas de romper una línea de calibra.py. Git indica que README.md también tiene cambios no guardados que sí quieres conservar. El último commit del archivo de código funcionaba y no tienes cambios preparados en el índice.",
                "¿Cómo recuperarías el código sin arriesgar el README ni reescribir el historial?",
                new[] {
                    "Revisar el diff, guardar una copia si hay algo útil y restaurar solo calibra.py desde el estado conocido.",
                    "Restaurar todos los archivos del árbol de trabajo al último commit.",
                    "Mover HEAD hacia atrás y descartar todo el estado local.",
                    "Incluir ambos archivos en un nuevo commit incorrecto para resolver más tarde."
                }, 0,
                "Identifica el cambio con el diff y limita la recuperación a un archivo. En el caso descrito no hay cambios preparados: una restauración de ese archivo no toca README.md ni modifica commits. Guardar una copia antes protege cualquier trabajo útil que el diff revele.",
                "Recupera un archivo sin perder cambios no relacionados"),
            new(
                "Una corrección defectuosa se ha publicado y dos compañeros ya tienen el commit. El resto del trabajo compartido funciona. Quieres que quede constancia de la recuperación.",
                "¿Qué estrategia respeta el historial compartido?",
                new[] {
                    "Borrar el repositorio y volver a crearlo desde un ZIP del estado anterior.",
                    "Mover el historial remoto hacia atrás para ocultar el commit problemático.",
                    "Revertir ese commit con uno nuevo, comprobar el diff y repetir la prueba funcional.",
                    "Restaurar una copia local sin commit y comunicar que la rama compartida ya cambió."
                }, 2,
                "Revertir aplica el efecto inverso como un nuevo commit, de modo que deja rastro y no obliga a reescribir el trabajo que otros ya descargaron. Revisar posibles conflictos y ejecutar pruebas sigue siendo necesario antes de publicar la recuperación.",
                "Conserva el historial compartido al deshacer un fallo"),
            new(
                "El compilador falla tras introducir un cambio que mezcla formato, configuración y lógica en un único diff de ochenta líneas. El objetivo es que otra persona pueda revisar y revertir cada modificación por separado.",
                "¿Qué preparación ayuda más a aislar la causa y facilitar la revisión?",
                new[] {
                    "Dividir arbitrariamente cada veinte líneas y no ejecutar ninguna prueba hasta el final.",
                    "Separar cambios por intención, revisar y probar cada unidad lógica, y guardarla en un commit con mensaje concreto.",
                    "Cambiar el nombre de la rama; Git separará los cambios según el tipo de archivo.",
                    "Guardar capturas del editor en lugar de conservar el diff y un historial verificable."
                }, 1,
                "Lo pequeño es útil cuando cada commit tiene una intención y un estado comprobable, no solo pocas líneas. La revisión del diff evita mezclar modificaciones sin relación y permite repetir las comprobaciones o revertir una unidad concreta.",
                "Diseña commits pequeños, coherentes y comprobables")
        },
        new MasteryChallenge[]
        {
            new(
                "Una clave de API se guardó por error en un commit publicado. Ahora el archivo está en .gitignore y la última versión ya no contiene la clave. Puede haber copias del historial.",
                "¿Qué acción reduce de verdad el riesgo de uso de la clave expuesta?",
                new[] {
                    "Esperar a que el alojamiento sincronice .gitignore con los commits antiguos.",
                    "Renombrar la variable en el código y conservar el mismo valor de la clave.",
                    "Revocar o rotar la clave expuesta, revisar su uso y no volver a guardar el reemplazo en Git.",
                    "Eliminar la línea de la rama actual sin cambiar la clave en el proveedor."
                }, 2,
                "Gitignore evita añadir ciertos archivos no rastreados; no despublica valores copiados ni modifica commits anteriores. La retirada de historial puede ser parte de la limpieza, pero no inutiliza copias que ya existen: revocar o rotar la credencial va primero.",
                "Contiene una exposición sin confiar en borrar el archivo"),
            new(
                "Desarrollo usa SQLite local; una prueba integrada usa un servidor con un token. El nuevo miembro del equipo pide un ejemplo que pueda copiar para preparar su entorno sin conocer el token de nadie.",
                "¿Qué debe enviarse al repositorio?",
                new[] {
                    "El .env de pruebas con el token real, porque la rama no se usa en producción.",
                    "Un token real en una captura y las instrucciones para copiarlo manualmente.",
                    "Un solo archivo con todos los valores reales codificados como Base64.",
                    "Un .env.example con nombres y valores inocuos; el token real se inyecta por un canal fuera del repositorio."
                }, 3,
                "Un ejemplo documenta contratos de configuración, no comparte credenciales. Nombres de variables, puertos de muestra y valores ficticios son suficientes para orientarse. Base64 no protege secretos y una cuenta de prueba también merece separación y revocabilidad.",
                "Separa configuración reproducible de credenciales"),
            new(
                "Al arrancar, falta la variable de autenticación. Otro servicio escribe su configuración completa en el registro para depurar fallos. Los registros también se usan para soporte.",
                "¿Qué comportamiento conviene implementar en el servicio nuevo?",
                new[] {
                    "Validar al arrancar, indicar solo el nombre del campo que falta y detener la operación que requiere esa credencial.",
                    "Generar una clave compartida por defecto para que el proceso no se detenga.",
                    "Imprimir todas las variables con sus valores y confiar en que soporte las elimine.",
                    "Continuar sin autenticación y corregirlo cuando haya usuarios."
                }, 0,
                "El error debe ser accionable sin revelar valores. Una validación temprana evita llamadas que no pueden autenticarse y no degrada silenciosamente los controles. Registra el campo y el diagnóstico, no la credencial ni el entorno completo.",
                "Diagnostica configuración ausente sin filtrar valores")
        },
        new MasteryChallenge[]
        {
            new(
                "Dos personas ejecutan los diagnósticos. Tu portátil pasa porque arrastra un paquete global; el entorno recién creado falla. No puedes asumir que sus instalaciones previas coinciden.",
                "¿Qué entrega demuestra mejor que el laboratorio es reproducible?",
                new[] {
                    "Un vídeo de la última ejecución correcta en tu propio portátil.",
                    "Requisitos y pasos versionados, ejecución limpia de la receta, pruebas registradas y un fallo controlado documentado.",
                    "Una copia de todos tus paquetes locales, sin indicar comandos o versiones compatibles.",
                    "Un archivo README con «funciona en mi equipo» y sin resultado verificable."
                }, 1,
                "La reproducción parte de un estado conocido y no depende de ajustes recordados por una persona. Registra el comando, el resultado y un fallo esperado para acreditar tanto la ruta normal como el diagnóstico. Un vídeo de un entorno ya preparado no prueba una reconstrucción.",
                "Entrega una receta verificable en una máquina limpia"),
            new(
                "El mismo diagnóstico se inicia sin error desde una terminal y falla en el entorno de integración. El README se limita a enumerar programas y no detalla la ejecución ni el resultado esperado.",
                "¿Cómo convertirías el fallo en una comprobación útil para otros?",
                new[] {
                    "Fijar versiones y directorio de ejecución; documentar un comando no interactivo con salida/código esperados y repetirlo en un entorno limpio.",
                    "Añadir «si falla, prueba hasta que funcione» y omitir el código de salida.",
                    "Ejecutar otra vez solo en la terminal que ya funciona y guardar una captura.",
                    "Copiar los secretos del entorno de integración a un README para eliminar diferencias."
                }, 0,
                "Una prueba reproducible explicita sus entradas, contexto y criterio de éxito; el código de salida permite automatizar la comprobación. Mantén los secretos fuera del repositorio y usa datos inocuos para el diagnóstico.",
                "Define entradas y resultados que otro entorno pueda contrastar"),
            new(
                "El script de inventario detecta que el cliente SQL no está instalado. El enunciado permite diagnosticar dependencias ausentes, pero no quiere que un despliegue incompleto se marque como listo.",
                "¿Cómo se reflejan correctamente ambas cosas en el informe y la prueba?",
                new[] {
                    "Convertir la ausencia del cliente en una respuesta SQL fingida para que todo dé verde.",
                    "Borrar esa prueba: si el despliegue no incluye el cliente, el resultado no interesa.",
                    "Tratar todo el laboratorio como fallido, incluida la capacidad de detectar la ausencia.",
                    "Acreditar que el diagnóstico identificó la ausencia y marcar por separado que el servicio dependiente no está listo."
                }, 3,
                "Una comprobación de diagnóstico puede funcionar al detectar un problema real. Eso no equivale a certificar que la dependencia o el despliegue estén operativos. Separar ambos estados y documentar el resultado esperado evita falsos positivos.",
                "Distingue diagnóstico correcto de sistema listo")
        },
        new MasteryChallenge[]
        {
            new(
                "La puerta de ECO combina un servicio C#, una base de datos de laboratorio y un script Python. El script solo pasa desde la terminal de un compañero; el ejecutable C# corre, pero el código no se recompila. Un commit reciente mezcla ajustes de entorno con lógica.",
                "¿Qué plan entrega la evidencia más sólida sin mezclar causas?",
                new[] {
                    "Revertir todo el historial y copiar el entorno del compañero como solución definitiva.",
                    "Si el ejecutable C# responde, abrir la puerta sin volver a compilar ni probar Python.",
                    "Instalar varias versiones en la máquina a la vez hasta que las tres piezas respondan.",
                    "Registrar SDK e intérprete efectivos, probar cada pieza aislada, acotar el diff y reproducir la reparación desde una receta limpia."
                }, 3,
                "El caso contiene al menos dos síntomas independientes. Compilar, ejecutar, aislar una dependencia y recuperar un cambio son pruebas diferentes. Observa primero, corrige de forma acotada y vuelve a comprobar la integración para demostrar qué cambió y por qué.",
                "Integra diagnóstico, recuperación y reproducción sin confundir causas"),
            new(
                "Al recuperar un archivo desde Git, el servicio vuelve a iniciar. Un revisor observa que la receta usa una clave de tu máquina y no incluye una prueba del estado defectuoso. El servicio debe poder diagnosticarse también sin esa clave.",
                "¿Qué evidencia completa la validación del piloto?",
                new[] {
                    "Guardar el valor de la clave en Git y comparar las capturas antes y después.",
                    "Cerrar el piloto al ver que el proceso inicia, sin verificar qué parte se recuperó.",
                    "Reproducir el fallo con datos inocuos, documentar recuperación y condiciones, y validar la receta limpia sin la clave real.",
                    "Evitar ejecutar la receta de nuevo para no alterar el resultado del primer arranque."
                }, 2,
                "Un arranque puntual no demuestra reproducibilidad. Una prueba con fallo controlado y sin credenciales reales deja verificar la detección y la recuperación en otro equipo. La evidencia debe delimitar qué se probó y qué no.",
                "Acredita la recuperación sin arrastrar secretos o supuestos locales"),
            new(
                "Un participante acierta las preguntas del piloto y copia las instrucciones. En una segunda variante, la carpeta inicial cambia y el intérprete seleccionado ya no es el que esperaba. No aporta salidas ni explica qué verificó.",
                "¿Qué criterio distingue dominio transferible de repetir una receta?",
                new[] {
                    "Dar el ejercicio por dominado porque ya respondió bien en la primera pantalla.",
                    "Pedir que localice la causa nueva, corrija solo lo necesario, reproduzca las pruebas y explique los límites con evidencias.",
                    "Medir solo tiempo y número de clics, aunque el servicio no vuelva a funcionar.",
                    "Mostrar la solución antes de mirar qué decisiones toma en la variante."
                }, 1,
                "Transferir implica interpretar evidencias en un caso nuevo, resolver con cambios justificados y demarcar el alcance de las pruebas. Entregar comandos que funcionaban en otro directorio no demuestra que la persona comprenda el entorno actual.",
                "Demuestra dominio resolviendo y explicando un caso nuevo")
        }
    };
}
