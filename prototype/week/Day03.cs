using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

internal static class Day03
{
    internal static MissionSpec Spec => new(
        "La cámara aislada",
        "Intérprete y entorno virtual",
        "La placa metálica guarda un programa de calibración. ECO: «En la nave se ejecutaba bien; aquí no sé ni qué intérprete está usando. Antes de tocar el sistema, construye un entorno que podamos repetir».",
        "Un intérprete ejecuta el código Python. `python --version` indica qué versión se ejecuta; no demuestra que un proyecto tenga las mismas dependencias. Dos proyectos pueden usar la misma versión de Python y necesitar paquetes distintos. Un entorno virtual tiene su propio prefijo y directorio de paquetes. Su Python sigue dependiendo de una instalación base: no es una máquina virtual ni un aislamiento de seguridad.\n\n`python -m venv` crea el entorno. Activarlo cambia PATH para esa terminal, pero no es obligatorio: aquí ejecutamos directamente su Python. En una terminal normal, comprueba `sys.executable` y compara `sys.prefix` con `sys.base_prefix`. La opción `include-system-site-packages = false` evita heredar los paquetes de la instalación base; además, esta práctica comprueba que los paquetes de usuario están deshabilitados.\n\nUna receta reproducible declara versión y dependencias, reconstruye el entorno en otra carpeta y repite la prueba. Este programa solo usa la biblioteca estándar: creamos con `--without-pip` y no instalamos paquetes ni usamos red. Si tu proyecto sí los necesita, declara dependencias y versiones; no copies el entorno virtual entre equipos.",
        "Identifica el Python real. Crea y verifica un entorno, ejecuta la calibración y repite la operación en otro directorio. Registra el valor común y la decisión sobre paquetes globales. Se necesita Python 3.8 o superior con el módulo estándar venv.",
        new[] {
            "Prueba python --version; help enumera las órdenes de esta consola. No se admiten comandos arbitrarios.",
            "La primera carpeta se llama base. En nuestra consola: crear base, verificar base, ejecutar base. Cada orden lanza una comprobación real; usa el resultado para la siguiente.",
            "Ahora usa replica en lugar de base. Cuando coincidan los dos valores, registra: registrar <valor común> sin-globales."
        },
        "La calibración es reproducible. Una pauta grabada en la placa te guía hacia una caja de registros atrapada en el fuselaje.");

    internal static ILab Open(string root) => new VirtualEnvLab(root);

    private sealed class VirtualEnvLab : ILab
    {
        private const string Module =
            "import json\n" +
            "muestras = [610, 627, 635]\n" +
            "print(json.dumps({'calibracion': round(sum(muestras) / len(muestras))}))\n";
        private const string Verify =
            "import site,sys; print('FDE_ENV_OK' if sys.prefix != sys.base_prefix and site.ENABLE_USER_SITE is False else 'FDE_ENV_INVALID')";
        private static readonly Regex Calibration = new(@"""calibracion""\s*:\s*([0-9]{1,6})", RegexOptions.CultureInvariant);
        private static readonly Regex Version = new(@"^Python (3)\.([0-9]+)\.[0-9]+", RegexOptions.CultureInvariant);
        private readonly string _artifact;
        private readonly Env[] _environments;
        private (string File, string[] Prefix)? _python;
        private string _version = "";
        private bool _done;

        internal VirtualEnvLab(string root)
        {
            _artifact = Path.Combine(root, "day03");
            EnsureDirectory(_artifact);
            _environments = new[] { new Env("base"), new Env("replica") };
        }

        public LabResult Execute(string input)
        {
            if (_done) return new(true, "La calibración ya está registrada.", true);
            var cmd = (input ?? "").Trim();
            if (cmd.Length > 120) return No("La orden supera el límite de esta consola.");
            var args = cmd.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            try
            {
                if (args.Length == 1 && (args[0] == "help" || args[0] == "ayuda"))
                    return Yes("python --version · crear <base|replica> · verificar <base|replica> · ejecutar <base|replica> · registrar <valor> sin-globales\nLa consola solo ejecuta operaciones locales fijas.");
                if (args.SequenceEqual(new[] { "python", "--version" })) return Identify();
                if (args.Length == 3 && args[0] == "registrar") return Register(args[1], args[2]);
                if (args.Length != 2) return No("Orden desconocida o incompleta. Usa help.");
                var env = _environments.FirstOrDefault(e => e.Name == args[1]);
                if (env is null) return No("Solo existen las carpetas base y replica en este laboratorio.");
                return args[0] switch
                {
                    "crear" => CreateEnvironment(env),
                    "verificar" => VerifyEnvironment(env),
                    "ejecutar" => RunCalibration(env),
                    _ => No("Orden desconocida. Usa help.")
                };
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                return No("No se pudo acceder a la carpeta aislada. Comprueba los permisos del perfil y reintenta.");
            }
        }

        private LabResult Identify()
        {
            var candidates = OperatingSystem.IsWindows()
                ? new[] { (File: "py", Prefix: new[] { "-3" }), (File: "python", Prefix: Array.Empty<string>()), (File: "python3", Prefix: Array.Empty<string>()) }
                : new[] { (File: "python3", Prefix: Array.Empty<string>()), (File: "python", Prefix: Array.Empty<string>()) };
            _python = null;
            foreach (var candidate in candidates)
            {
                var executable = FindPython(candidate.File);
                if (executable is null) continue;
                var result = Run(executable, candidate.Prefix.Concat(new[] { "-I", "-B", "--version" }), _artifact);
                var version = Version.Match(result.Output.Trim());
                if (result.Code == 0 && version.Success && int.TryParse(version.Groups[2].Value, out var minor) && minor >= 8)
                {
                    _python = (executable, candidate.Prefix);
                    _version = version.Value;
                    return Yes($"{_version} detectado. Ahora crea un entorno con «crear base».");
                }
            }
            return No("No se encontró un Python 3.8 o superior utilizable en PATH. No se generó evidencia: instala o habilita Python con venv, reinicia el juego y vuelve a comprobar.");
        }

        private LabResult CreateEnvironment(Env env)
        {
            if (!_python.HasValue) return No("Primero identifica el intérprete con python --version.");
            if (env.Name == "replica" && _environments[0].Value is null)
                return No("Primero ejecuta la calibración en el entorno base para tener un resultado que comparar.");
            // A fresh private directory avoids truncating or reusing an existing venv.
            string name = env.Name + "-" + Guid.NewGuid().ToString("N")[..10];
            string working = Path.Combine(_artifact, name);
            EnsureDirectory(working);
            var venv = Path.Combine(working, ".venv");
            var python = _python.Value;
            var create = Run(python.File, python.Prefix.Concat(new[] { "-I", "-B", "-m", "venv", "--without-pip", "--copies", venv }), working);
            if (create.Code != 0)
                return No(create.Code is null
                    ? "La creación real se interrumpió o agotó el tiempo. No se acreditó el paso; puedes reintentar."
                    : $"Python no pudo crear el entorno (salida {create.Code}). Verifica que tu instalación incluya venv. No se descargó nada.");
            var environmentPython = Path.Combine(venv, OperatingSystem.IsWindows() ? Path.Combine("Scripts", "python.exe") : Path.Combine("bin", "python"));
            if (!File.Exists(environmentPython) || new FileInfo(environmentPython).LinkTarget is not null)
                return No("venv no dejó un intérprete privado reconocido. No se acreditó el paso.");
            var script = Path.Combine(working, "calibracion.py");
            File.WriteAllText(script, Module, new UTF8Encoding(false));
            env.Root = working;
            env.Executable = environmentPython;
            env.Verified = false;
            env.Value = null;
            if (env.Name == "base") _environments[1].Value = null;
            return Yes($"{env.Name}: entorno virtual real creado sin pip. Ahora usa verificar {env.Name} para comprobar el aislamiento; crearlo no basta.");
        }

        private static LabResult VerifyEnvironment(Env env)
        {
            if (env.Executable is null || env.Root is null) return No("Primero crea ese entorno.");
            string config = Path.Combine(env.Root, ".venv", "pyvenv.cfg");
            if (!File.Exists(config) || new FileInfo(config).LinkTarget is not null ||
                !File.ReadLines(config).Any(l => string.Equals(l.Trim(), "include-system-site-packages = false", StringComparison.OrdinalIgnoreCase)))
                return No("pyvenv.cfg no demuestra que los paquetes globales estén excluidos.");
            var result = Run(env.Executable, new[] { "-I", "-B", "-c", Verify }, env.Root);
            env.Verified = result.Code == 0 && result.Output.Trim() == "FDE_ENV_OK";
            if (!env.Verified)
                return No("No se demostraron un prefijo independiente y paquetes de usuario deshabilitados. Vuelve a crear ese entorno.");
            return Yes($"{env.Name}: prefijo virtual distinto del prefijo base; paquetes de usuario deshabilitados; include-system-site-packages = false.");
        }

        private static LabResult RunCalibration(Env env)
        {
            if (!env.Verified || env.Executable is null || env.Root is null) return No("Verifica el aislamiento del entorno antes de ejecutar.");
            var script = Path.Combine(env.Root, "calibracion.py");
            if (!File.Exists(script) || new FileInfo(script).LinkTarget is not null || new FileInfo(script).Length > 2048 ||
                !string.Equals(File.ReadAllText(script), Module, StringComparison.Ordinal))
                return No("El programa del laboratorio no es el original. Vuelve a crear ese entorno.");
            // Execute the fixed original module as -c, not arbitrary local input.
            var result = Run(env.Executable, new[] { "-I", "-B", "-c", Module }, env.Root);
            var measurement = Calibration.Match(result.Output);
            if (result.Code != 0 || !measurement.Success)
                return No("El programa no entregó una calibración válida. No se acreditó el paso; puedes reintentar.");
            env.Value = measurement.Groups[1].Value;
            return Yes($"{env.Name}: calibración = {env.Value}. Se ejecutó el programa con el intérprete del entorno y sin cargar paquetes globales.");
        }

        private LabResult Register(string value, string isolation)
        {
            if (_environments.Any(e => !e.Verified || e.Value is null))
                return No("Debes verificar y ejecutar el programa en los dos entornos antes de registrar.");
            if (!string.Equals(_environments[0].Value, _environments[1].Value, StringComparison.Ordinal) || value != _environments[0].Value)
                return No("El valor debe coincidir con las dos ejecuciones. Revisa las salidas.");
            if (isolation != "sin-globales") return No("Registra también qué aislamiento comprobaste. Consulta pyvenv.cfg con «verificar base».");
            var log = Path.Combine(_artifact, "entornos.md");
            if (new FileInfo(log).LinkTarget is not null) return No("No se puede guardar la evidencia en un archivo enlazado.");
            File.WriteAllText(log,
                "# Día 3 · Calibración reproducible\n\n" +
                $"- Intérprete detectado: {_version}.\n- Dependencias externas: ninguna; solo biblioteca estándar.\n" +
                "- Receta: crear en dos directorios independientes con `python -m venv --without-pip --copies .venv`; " +
                "ejecutar el Python del entorno (no requiere activar PATH).\n" +
                "- Comprobado en ambos: prefijo virtual distinto, paquetes de usuario desactivados y `include-system-site-packages = false`.\n" +
                $"- Calibración base: `{value}`; réplica: `{value}`.\n" +
                "- Si cambian las dependencias, decláralas y repite la creación, no copies el venv entre equipos.\n",
                new UTF8Encoding(false));
            _done = true;
            return new(true, "El programa produjo el mismo resultado en dos entornos aislados. Evidencia: day03/entornos.md.", true);
        }

        private static string FindPython(string name)
        {
            var suffix = OperatingSystem.IsWindows() ? ".exe" : "";
            foreach (string part in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
            {
                string dir = part.Trim().Trim('"');
                if (!Path.IsPathFullyQualified(dir)) continue;
                if (OperatingSystem.IsWindows() && dir.TrimEnd(Path.DirectorySeparatorChar).EndsWith("WindowsApps", StringComparison.OrdinalIgnoreCase)) continue;
                string file = Path.Combine(dir, name + suffix);
                if (File.Exists(file)) return file;
            }
            return null;
        }

        private static void EnsureDirectory(string path)
        {
            if (new DirectoryInfo(path).LinkTarget is not null) throw new IOException("Directorio enlazado no permitido.");
            Directory.CreateDirectory(path);
        }

        private static (int? Code, string Output) Run(string executable, IEnumerable<string> args, string working)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            using var process = new Process();
            process.StartInfo = new ProcessStartInfo(executable)
            {
                UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = working
            };
            foreach (var argument in args) process.StartInfo.ArgumentList.Add(argument);
            try
            {
                if (!process.Start()) return (null, "");
                var stdout = Read(process.StandardOutput, timeout.Token);
                var stderr = Read(process.StandardError, timeout.Token);
                Task.WhenAll(process.WaitForExitAsync(timeout.Token), stdout, stderr).GetAwaiter().GetResult();
                return (process.ExitCode, stdout.Result + stderr.Result);
            }
            catch (OperationCanceledException)
            {
                try { if (!process.HasExited) process.Kill(entireProcessTree: true); }
                catch (Exception ex) when (ex is InvalidOperationException or Win32Exception) { }
                return (null, "");
            }
            catch (Exception ex) when (ex is IOException or InvalidOperationException or Win32Exception)
            {
                return (null, "");
            }
        }

        private static async Task<string> Read(StreamReader reader, CancellationToken token)
        {
            var buffer = new char[1024];
            var text = new StringBuilder();
            int n;
            while ((n = await reader.ReadAsync(buffer.AsMemory(), token).ConfigureAwait(false)) != 0)
                if (text.Length < 4096) text.Append(buffer, 0, Math.Min(n, 4096 - text.Length));
            return text.ToString();
        }

        private static LabResult Yes(string s) => new(true, s, false);
        private static LabResult No(string s) => new(false, s, false);

        private sealed class Env
        {
            public readonly string Name;
            public string Root;
            public string Executable;
            public string Value;
            public bool Verified;
            public Env(string name) { Name = name; }
        }
    }
}
