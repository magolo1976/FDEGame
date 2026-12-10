#nullable enable
using System;
using System.IO;

internal static class Day07
{
    internal static MissionSpec Spec => new(
        "La puerta de los ecos", "Evaluación y consolidación · Entorno reproducible y diagnóstico",
        "El disco ha abierto una ventana temporal. ECO entrega una copia que antes funcionaba y que ahora no completa el diagnóstico. Esta vez no conoce la causa de antemano.",
        "Evaluación de transferencia. Tienes una copia nueva e imperfecta, un diagnóstico que devuelve códigos de salida y un historial local. Antes de cambiar nada, recoge la evidencia y decide si falta una herramienta, una ruta o una configuración compatible. Recupera solo lo necesario. Después vuelve a probar en una copia limpia, documenta las limitaciones y registra la corrección.\n\nECO verifica los comportamientos observables. Tu explicación debe distinguir síntoma, evidencia, causa, intervención y comprobación posterior. No hay pistas con la solución, no se pierden vidas y puedes reintentar sin declarar un resultado que no observaste.",
        "Investiga la copia sin alterar tu laboratorio del día anterior. Usa `ayuda` para consultar la referencia del terminal y entrega una explicación propia al terminar.",
        new[] { "Registra el primer fallo sin hacer cambios. Clasifícalo por el código de salida y la salida observada.", "Busca la diferencia mínima respecto de una revisión que funcionaba.", "Comprueba que el resultado no depende de la carpeta actual y explícita qué no has verificado." },
        "La puerta se abre. Al otro lado, un reloj proyecta la fecha del accidente: es imposible. El disco marca el rumbo del fragmento 008, en otra época. Fin del piloto.");

    internal static ILab Open(string root) => new Assessment(root);

    private sealed class Assessment : ILab
    {
        private readonly KernelFiles _fs;
        internal Assessment(string root) => _fs = new KernelFiles(root, "day07");

        private (bool ok, string detail) Prepare()
        {
            if (_fs.Has("evaluacion-iniciada.txt")) return (true, "");
            var versions = _fs.Versions();
            if (!versions.ok) return versions;
            _fs.Ensure("diagnose.py", KernelFiles.Script);
            _fs.Ensure("perfil.json", KernelFiles.Profile);
            _fs.Ensure(".gitignore", ".env\n.env.*\n!.env.example\n");
            _fs.Ensure("README.md", KernelFiles.Readme);
            var baseline = _fs.Commit("Estado conocido antes del incidente");
            if (!baseline.ok) return baseline;
            _fs.Write("perfil.json", KernelFiles.FaultProfile);
            _fs.Write("evaluacion-iniciada.txt", "Incidente recreado en copia independiente, solo en este laboratorio.\n");
            return (true, "");
        }

        public LabResult Execute(string input)
        {
            var command = KernelFiles.Normalize(input);
            if (command is "ayuda" or "help")
                return new(true, "Referencia: estado (inventario/diferencias) · historial · probar · restaurar perfil · pruebas · documentar · registrar · cerrar. No se ejecutan comandos de shell.", false);
            try
            {
                var ready = Prepare();
                if (!ready.ok) return Fail(ready.detail);
                switch (command)
                {
                    case "estado":
                        var diff = _fs.Git("status", "--short", "--untracked-files=no");
                        return new(diff.Code == 0, _fs.Status() + "\nDiferencias con la revisión de referencia:\n" +
                            (diff.Code == 0 && diff.Text.Length == 0 ? "(ninguna en los archivos versionados)" : diff.Text), false);
                    case "historial":
                        var log = _fs.Git("log", "-3", "--format=%h %s");
                        return new(log.Code == 0, log.Code == 0 ? log.Text : "No se pudo leer el historial local.", false);
                    case "probar":
                        var probe = _fs.Probe(_fs.Root);
                        if (probe.Code == 2 && probe.Text == KernelFiles.Fault && !_fs.Has("recuperacion.txt"))
                        {
                            _fs.Write("incidente.txt", "Antes de intervenir\nCódigo 2 · " + probe.Text + "\n");
                            return new(true, "Fallo real registrado. Código 2 · " + probe.Text, false);
                        }
                        if (!_fs.Has("recuperacion.txt")) return Fail("No se verificó la recuperación. Código " + probe.Code + " · " + probe.Text);
                        var baseline = _fs.Baseline();
                        return new(baseline.ok, baseline.detail, false);
                    case "restaurar perfil":
                        if (!_fs.Has("incidente.txt"))
                            return Fail("No cambies nada antes de registrar el síntoma inicial.");
                        if (_fs.Has("recuperacion.txt")) return new(true, "El perfil ya se recuperó.", false);
                        var restore = _fs.Git("restore", "--source=HEAD", "--worktree", "--", "perfil.json");
                        if (restore.Code != 0 || _fs.Read("perfil.json") != KernelFiles.Profile)
                            return Fail("No se pudo recuperar el perfil válido desde la revisión local.");
                        _fs.Write("recuperacion.txt", "git restore --source=HEAD --worktree -- perfil.json\nSe restauró solo el perfil versionado.\n");
                        return new(true, "Perfil restaurado desde Git. La intervención aún debe verificarse.", false);
                    case "pruebas":
                        if (!_fs.Has("local.txt")) return Fail("Verifica la recuperación en esta copia antes de reproducirla.");
                        var replay = _fs.Replicate("reproduccion.txt");
                        return new(replay.ok, replay.detail, false);
                    case "documentar":
                        if (!_fs.Has("reproduccion.txt")) return Fail("Documenta la recuperación después de recopilar las pruebas.");
                        _fs.Write("README.md", KernelFiles.Readme +
                            "\n## Incidente y recuperación\n\n" + _fs.Read("incidente.txt") +
                            "\n" + _fs.Read("recuperacion.txt") + "\n" + _fs.Read("local.txt") +
                            "\nPruebas: reproducción en una carpeta limpia, control negativo de schema y repetición tras restaurar el perfil.\n" +
                            "\nLímites: no se verificó otro equipo, una instalación nueva, paquetes externos o servicios de red.\n");
                        _fs.Write("documentacion.txt", "README actualizado con el síntoma, la intervención, la prueba y sus límites.\n");
                        return new(true, "Informe de recuperación incorporado al README.", false);
                    case "registrar":
                        if (!_fs.Has("documentacion.txt")) return Fail("Falta documentar la evidencia y sus límites.");
                        var revision = _fs.Commit("Evidencia de recuperacion del terminal", "incidente.txt", "recuperacion.txt", "local.txt", "reproduccion.txt");
                        if (revision.ok) _fs.Write("revision-final.txt", revision.detail + "\n");
                        return new(revision.ok, revision.detail, false);
                    case "cerrar":
                        if (!_fs.Has("revision-final.txt") || !_fs.Has("incidente.txt") || !_fs.Has("reproduccion.txt"))
                            return Fail("Aún faltan evidencias objetivas de diagnóstico, recuperación y registro.");
                        return new(true, "Evaluación técnica terminada: fallo observado, perfil restaurado sin tocar otros archivos, caso positivo y negativo, réplica limpia y dos hitos Git. Escribe ahora tu justificación para la bitácora.", true);
                    default:
                        return Fail("Operación no disponible. Escribe ayuda para ver la referencia.");
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            { return Fail("No pude completar la prueba en la copia aislada (" + ex.GetType().Name + "). Puedes reintentar."); }
        }

        private static LabResult Fail(string detail) => new(false, detail, false);
    }
}
