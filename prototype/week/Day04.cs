#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal static class Day04
{
    internal static MissionSpec Spec => new("El registro que retrocede", "Git: cambios pequeños y recuperación",
        "La caja de registros despierta. ECO: «Puedo recordar un límite de telemetría seguro. Si luego estropeamos una prueba, debemos poder volver a ese punto sin borrar el trabajo bueno».",
        "Git distingue tres cosas: los archivos que editas, la zona de preparación y el historial de commits. git status indica qué cambió y dónde está; git diff muestra cambios aún sin preparar. git add selecciona cambios para el siguiente commit y git commit crea un punto de recuperación. git log enseña los puntos ya guardados.\n\nUna modificación acotada es más fácil de localizar, explicar y recuperar. Guarda primero un cambio válido. Si el siguiente experimento rompe el diagnóstico, inspecciona el diff para comprobar qué archivo falló y recupera solo ese archivo desde el commit más reciente con git restore. No uses un reinicio de todo el repositorio para resolver un fallo en un archivo. Este laboratorio trabaja en un repositorio privado del juego.",
        "Misión: registra un pequeño ajuste de telemetría, comprueba el historial, provoca el fallo del sensor, identifica su causa y recupera solo telemetria.txt. Escribe help.",
        new[] {"Primero comprueba el estado. Aplica el ajuste solicitado con editar limite 12 y revisa qué cambió antes de preparar el archivo.", "Guarda solo telemetria.txt. Prueba después el fallo aislado: un límite igual a cero deja al sensor sin lecturas.", "El último commit bueno conserva el límite 12. Identifica el cambio exacto y restaura solo telemetria.txt; vuelve a probar."},
        "En la última anotación de la caja aparece el dibujo de una vasija sellada. Hay un refugio de roca al oeste.");

    internal static ILab Open(string root) => new GitLab(Path.Combine(root, "day04"));

    private sealed class GitLab : ILab
    {
        private const string Tracked = "telemetria.txt";
        private const string Good = "limite=12\n";
        private readonly string _root, _repo, _hooks;
        private string? _git;
        private int _step;
        private const string Help = "Comandos: git status | editar limite 12 | git diff | git add telemetria.txt | git commit | git log | simular fallo | probar | causa limite=0 | git restore telemetria.txt. Usa pasos para ver el objetivo actual. Git debe estar instalado y en PATH.";

        internal GitLab(string root)
        {
            _root = root;
            _repo = Path.Combine(root, "registro");
            _hooks = Path.Combine(root, "sin-hooks");
        }

        public LabResult Execute(string input)
        {
            string cmd = string.Join(" ", input.Trim().ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
            if (cmd == "help") return new(true, Help, false);
            try
            {
                if (!Setup(out string error)) return new(false, error, false);
                if (cmd == "pasos") return new(true, Next(), false);
                if (cmd == "reiniciar") return new(false, "Utiliza el reinicio de partida para crear otro laboratorio. No se toca ningún repositorio externo.", false);
                return cmd switch
                {
                    "git status" => ReadGit("Estado del repositorio", _step == 0 ? 1 : _step, "status", "--short"),
                    "editar limite 12" when _step == 1 => Edit(Good, 2, "Ajuste aplicado. Revisa git diff."),
                    "git diff" when _step == 2 || _step == 8 => ReadGit("Cambios en telemetria.txt", _step == 2 ? 3 : 9, "diff", "--", Tracked),
                    "git diff" => ReadGit("Cambios en telemetria.txt", _step, "diff", "--", Tracked),
                    "git add telemetria.txt" when _step == 3 => ReadGit("Archivo preparado para el commit", 4, "add", "--", Tracked),
                    "git commit" when _step == 4 => CommitGood(),
                    "git log" => ReadGit("Historial local", _step == 5 ? 6 : _step, "log", "-3", "--oneline"),
                    "simular fallo" when _step == 6 => Edit("limite=0\n", 7, "Experimento aplicado, sin preparar ni guardar en Git. Ejecuta probar."),
                    "probar" when _step == 7 && File.ReadAllText(DataPath) == "limite=0\n" => Save(8, "PRUEBA FALLIDA: 0 lecturas; el sensor necesita un límite positivo. Identifica el cambio con git diff."),
                    "causa limite=0" when _step == 9 => Save(10, "Causa confirmada: el diff reduce el límite de 12 a 0. Recupera solo telemetria.txt desde el último commit."),
                    "git restore telemetria.txt" when _step == 10 => ReadGit("Se recuperó únicamente telemetria.txt desde HEAD", 11, "restore", "--source=HEAD", "--worktree", "--", Tracked),
                    "probar" when _step >= 11 => Verify(),
                    _ => new(false, "Comando no disponible en este paso. " + Next(), false)
                };
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                return new(false, "No se pudo completar la operación del laboratorio. Comprueba permisos y vuelve a intentar. (" + ex.GetType().Name + ")", false);
            }
        }

        private string DataPath => Path.Combine(_repo, Tracked);
        private string StepPath => Path.Combine(_root, "paso.txt");

        private string Next() => (_step switch
        {
            0 => "Inspecciona git status.",
            1 => "Aplica editar limite 12.",
            2 => "Inspecciona git diff antes de preparar el cambio.",
            3 => "Prepara solo telemetria.txt.",
            4 => "Crea el commit.",
            5 => "Comprueba el historial con git log.",
            6 => "Introduce el fallo controlado.",
            7 => "Ejecuta probar y observa el fallo.",
            8 => "Inspecciona el diff real.",
            9 => "Registra qué lo causó (causa limite=N).",
            10 => "Restaura solo telemetria.txt.",
            _ => "Ejecuta probar para verificar la recuperación."
        });

        private bool Setup(out string error)
        {
            _git ??= FindGit();
            if (_git is null)
            {
                error = "No se encuentra git en PATH. Instala Git si falta y reinicia el juego para que herede PATH; tu progreso se conserva.";
                return false;
            }
            Directory.CreateDirectory(_repo);
            Directory.CreateDirectory(_hooks);
            if (!Directory.Exists(Path.Combine(_repo, ".git")))
            {
                string template = Path.Combine(_root, "plantilla-vacia");
                Directory.CreateDirectory(template);
                var init = Run("init", "--quiet", "--template=" + template);
                if (!init.Ok) { error = "No se pudo inicializar Git: " + init.Text; return false; }
            }
            if (!Run("rev-parse", "--verify", "HEAD").Ok)
            {
                File.WriteAllText(DataPath, "limite=10\n", new UTF8Encoding(false));
                var add = Run("add", "--", Tracked);
                var commit = add.Ok ? Run("commit", "-m", "Registro base de telemetria") : add;
                if (!commit.Ok) { error = "No se pudo guardar el registro base: " + commit.Text; return false; }
            }
            if (File.Exists(StepPath) && int.TryParse(File.ReadAllText(StepPath), out int saved)) _step = Math.Clamp(saved, 0, 12);
            error = "";
            return true;
        }

        private LabResult ReadGit(string description, int next, params string[] args)
        {
            var r = Run(args);
            return r.Ok ? Save(next, description + ":\n" + (string.IsNullOrWhiteSpace(r.Text) ? "(sin diferencias)" : r.Text)) : new(false, "Git no completó la operación: " + r.Text, false);
        }

        private LabResult CommitGood()
        {
            if (File.ReadAllText(DataPath) != Good || !Run("diff", "--quiet", "--", Tracked).Ok)
                return new(false, "El archivo preparado no coincide con el ajuste. Inspecciona el diff.", false);
            return ReadGit("Pequeño cambio guardado", 5, "commit", "-m", "Ajusta limite de telemetria a 12");
        }

        private LabResult Edit(string content, int next, string output)
        {
            File.WriteAllText(DataPath, content, new UTF8Encoding(false));
            return Save(next, output);
        }

        private LabResult Verify()
        {
            var clean = Run("status", "--porcelain");
            var log = Run("log", "-2", "--format=%h %s");
            if (File.ReadAllText(DataPath) != Good || !clean.Ok || !string.IsNullOrWhiteSpace(clean.Text) || !log.Ok)
                return new(false, "Todavía no se verifica la recuperación del ajuste bueno y un repositorio limpio.", false);
            File.WriteAllText(Path.Combine(_root, "README.md"), "# Día 4 · Caja de registros\n\nPRUEBA RECUPERADA: limite=12.\nCausa: un cambio sin commit dejó el límite a 0. Se verificó el diff, se restauró solo telemetria.txt desde HEAD y se comprobó el estado limpio.\n\nHistorial real (Git):\n\n" + log.Text + "\n");
            return Save(12, "PRUEBA APROBADA: 12 lecturas. El estado está limpio y el commit bueno sigue en el historial. Evidencia: day04/README.md.");
        }

        private LabResult Save(int step, string message)
        {
            if (step != _step) File.WriteAllText(StepPath, step.ToString(System.Globalization.CultureInfo.InvariantCulture));
            _step = step;
            return new(true, message, step == 12);
        }

        private static string? FindGit()
        {
            string basename = OperatingSystem.IsWindows() ? "git.exe" : "git";
            return (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator)
                .Select(p => p.Trim().Trim('"')).Where(Path.IsPathFullyQualified)
                .Select(p => Path.Combine(p, basename)).FirstOrDefault(File.Exists);
        }

        private (bool Ok, string Text) Run(params string[] args)
        {
            string gitDir = Path.Combine(_repo, ".git");
            var start = new ProcessStartInfo(_git!)
            {
                WorkingDirectory = _repo, UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardOutput = true, RedirectStandardError = true
            };
            foreach (var key in start.Environment.Keys.Where(k => k.StartsWith("GIT_", StringComparison.OrdinalIgnoreCase)).ToArray()) start.Environment.Remove(key);
            start.Environment["GIT_CONFIG_NOSYSTEM"] = "1";
            start.Environment["GIT_CONFIG_GLOBAL"] = OperatingSystem.IsWindows() ? "NUL" : "/dev/null";
            start.Environment["GIT_TERMINAL_PROMPT"] = "0";
            start.Environment["LC_ALL"] = "C";
            foreach (string a in new[] {"--no-pager", "--no-optional-locks", "-c", "core.hooksPath=" + _hooks, "-c", "core.autocrlf=false", "-c", "core.fsmonitor=false",
                "-c", "user.name=FDE Game", "-c", "user.email=local@example.invalid", "-c", "commit.gpgSign=false"}) start.ArgumentList.Add(a);
            if (args.Length != 0 && args[0] != "init")
                foreach (string a in new[] {"--git-dir=" + gitDir, "--work-tree=" + _repo}) start.ArgumentList.Add(a);
            foreach (string a in args) start.ArgumentList.Add(a);
            using var p = Process.Start(start) ?? throw new InvalidOperationException("Git no se inició.");
            var stdout = p.StandardOutput.ReadToEndAsync();
            var stderr = p.StandardError.ReadToEndAsync();
            if (!p.WaitForExit(3500) || !Task.WaitAll(new Task[] {stdout, stderr}, 500))
            {
                if (!p.HasExited) { try { p.Kill(true); } catch (InvalidOperationException) { } }
                return (false, "Tiempo de espera agotado.");
            }
            string text = (stdout.Result + stderr.Result).Trim();
            return (p.ExitCode == 0, text.Length <= 2500 ? text : text[..2500]);
        }
    }
}
