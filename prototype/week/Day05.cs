#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Diagnostics;
using System.Threading.Tasks;

internal static class Day05
{
    internal static MissionSpec Spec => new("La vasija sellada", "Configuración y secretos",
        "La vasija contiene un estabilizador. ECO detecta que sus parámetros normales y un código reservado se guardaron juntos. La calibración no es segura hasta separarlos.",
        "La configuración cambia entre entornos sin modificar el programa. Un puerto o un modo de ejecución pueden documentarse; una credencial no debe quedar en código, repositorios, capturas ni logs. Usa variables de entorno para pasar valores privados a un proceso y conserva un .env.example sin valores reales para que otros sepan qué necesitan. Un archivo .env debe quedar fuera del control de versiones; añadirlo a .gitignore no elimina una copia ya incluida en commits. Si se publicó una credencial real, lo primero es revocarla o rotarla.\n\nEn el ejercicio no se permiten secretos reales: el juego usa únicamente el marcador ficticio de la misión. Verificarás que un programa pueda recibirlo sin mostrarlo, que Git ignore el archivo privado y que las instrucciones públicas sigan visibles.",
        "Separa el modo de producción del código reservado. Deja una plantilla rastreable, comprueba los resultados de Git y arranca el laboratorio de forma segura. No introduzcas datos reales. Escribe help.",
        new[] {"Empieza con inventario. MODO es configuración pública; CLAVE_LAB es un valor ficticio que va al almacén privado.", "La plantilla explica los nombres, pero no contiene el valor. La regla de Git debe cubrir .env y no .env.example.", "Valida el arranque sin volcar valores. Si algo sensible ya se publicó, ocultar archivos o borrar logs no basta: rota la clave."},
        "La vasija se abre y señala un módulo de calibración desprendido del terminal. Su baliza responde desde el borde del cráter.");

    internal static ILab Open(string root) => new ConfigLab(Path.Combine(root, "day05"));

    private sealed class ConfigLab : ILab
    {
        private const string PrivateToken = "MARCADOR-LOCAL-FICTICIO-05";
        private const string Help = "Comandos fijos: inventario | separar modo | mover clave a .env | crear .env.example | ignorar .env | verificar git | arrancar | rotar | pasos. No pegues ni escribas valores: el juego proporciona únicamente el marcador ficticio.";
        private readonly string _root, _repo;
        private int _step;
        internal ConfigLab(string root) { _root = root; _repo = Path.Combine(root, "configuracion"); }

        public LabResult Execute(string input)
        {
            string cmd = string.Join(" ", input.Trim().ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
            if (cmd == "help") return new(true, Help, false);
            try
            {
                Directory.CreateDirectory(_repo);
                if (File.Exists(Path.Combine(_root, "paso.txt")) && int.TryParse(File.ReadAllText(Path.Combine(_root, "paso.txt")), out int saved))
                    _step = Math.Clamp(saved, 0, 8);
                return cmd switch
                {
                    "pasos" => new(true, Next(), false),
                    "inventario" => Save(Math.Max(1, _step), "Inventario · MODO=produccion (público); CLAVE_LAB presente (valor oculto). Debes separarlos antes del arranque."),
                    "separar modo" when _step == 1 => Write("config.public", "MODO=produccion\n", 2, "Modo documentable guardado en config.public."),
                    "mover clave a .env" when _step == 2 => Write(".env", "CLAVE_LAB=" + PrivateToken + "\n", 3, "Valor ficticio trasladado a .env. No se imprime."),
                    "crear .env.example" when _step == 3 => Write(".env.example", "MODO=produccion\nCLAVE_LAB=\n", 4, "Plantilla guardada. No contiene el valor privado."),
                    "ignorar .env" when _step == 4 => Write(".gitignore", ".env\n", 5, "Regla guardada. .env.example debe seguir visible."),
                    "verificar git" when _step == 5 => VerifyGit(),
                    "arrancar" when _step == 6 => StartLab(),
                    "rotar" when _step >= 7 => Finish(),
                    _ => new(false, "Operación no disponible. " + Next(), false)
                };
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or System.ComponentModel.Win32Exception)
            {
                return new(false, "No se pudo completar la operación local. Comprueba permisos y vuelve a intentar. (" + ex.GetType().Name + ")", false);
            }
        }

        private string Next() => _step switch
        {
            0 => "Clasifica los datos con inventario.",
            1 => "Guarda el modo como configuración pública.",
            2 => "Mueve el valor ficticio al archivo privado.",
            3 => "Crea la plantilla pública sin el valor.",
            4 => "Añade una regla que ignore el archivo privado.",
            5 => "Verifica con Git que .env está ignorado y que .env.example no.",
            6 => "Arranca el laboratorio sin imprimir el valor.",
            _ => "Simula la rotación requerida si el valor se hubiera publicado."
        };

        private LabResult VerifyGit()
        {
            string exe = OperatingSystem.IsWindows() ? "git.exe" : "git";
            string? bin = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator)
                .Select(p => p.Trim().Trim('"')).Where(Path.IsPathFullyQualified)
                .Select(p => Path.Combine(p, exe)).FirstOrDefault(File.Exists);
            if (bin is null) return new(false, "Git no está en PATH; la regla no se dará por verificada hasta ejecutar Git.", false);
            string hooks = Path.Combine(_root, "sin-hooks");
            string template = Path.Combine(_root, "plantilla-vacia");
            Directory.CreateDirectory(hooks);
            Directory.CreateDirectory(template);
            int Run(params string[] args)
            {
                var info = new ProcessStartInfo(bin) { WorkingDirectory = _repo, UseShellExecute = false, CreateNoWindow = true,
                    RedirectStandardOutput = true, RedirectStandardError = true };
                foreach (string key in info.Environment.Keys.Where(k => k.StartsWith("GIT_", StringComparison.OrdinalIgnoreCase)).ToArray()) info.Environment.Remove(key);
                info.Environment["GIT_CONFIG_NOSYSTEM"] = "1";
                info.Environment["GIT_CONFIG_GLOBAL"] = OperatingSystem.IsWindows() ? "NUL" : "/dev/null";
                info.Environment["GIT_TERMINAL_PROMPT"] = "0";
                foreach (string a in new[] {"--no-pager", "-c", "core.hooksPath=" + hooks, "-c", "core.fsmonitor=false"}) info.ArgumentList.Add(a);
                if (args[0] != "init")
                {
                    info.ArgumentList.Add("--git-dir=" + Path.Combine(_repo, ".git"));
                    info.ArgumentList.Add("--work-tree=" + _repo);
                }
                foreach (string a in args) info.ArgumentList.Add(a);
                using var process = Process.Start(info) ?? throw new InvalidOperationException("Git no se inició.");
                var output = process.StandardOutput.ReadToEndAsync();
                var error = process.StandardError.ReadToEndAsync();
                if (!process.WaitForExit(3500) || !Task.WaitAll(new Task[] {output, error}, 500))
                {
                    if (!process.HasExited) { try { process.Kill(true); } catch (InvalidOperationException) { } }
                    return -1;
                }
                return process.ExitCode;
            }
            if (!Directory.Exists(Path.Combine(_repo, ".git")) && Run("init", "--quiet", "--template=" + template) != 0)
                return new(false, "Git no pudo inicializar el repositorio de configuración.", false);
            if (Run("check-ignore", "-q", "--", ".env") != 0 || Run("check-ignore", "-q", "--", ".env.example") != 1
                || Run("ls-files", "--error-unmatch", "--", ".env") != 1)
                return new(false, "Git no confirma una separación segura: .env se debe ignorar y no debe estar ya rastreado.", false);
            return Save(6, "Git confirmó: .env ignorado y no rastreado; .env.example disponible para añadir. No se usa un remoto.");
        }

        private LabResult StartLab()
        {
            string mode = Read("config.public");
            string privateConfig = Read(".env");
            string template = Read(".env.example");
            string ignore = Read(".gitignore");
            if (mode != "MODO=produccion\n" || privateConfig != "CLAVE_LAB=" + PrivateToken + "\n" ||
                template != "MODO=produccion\nCLAVE_LAB=\n" || ignore != ".env\n")
                return new(false, "Configuración incompleta. Revisa los archivos del laboratorio sin imprimir ningún valor privado.", false);
            var entorno = new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["MODO"] = mode.Split('=')[1].Trim(),
                ["CLAVE_LAB"] = privateConfig.Split('=')[1].Trim()
            };
            bool calibration = entorno["MODO"] == "produccion" && entorno["CLAVE_LAB"] == PrivateToken;
            return calibration ? Save(7, "Arranque de calibración aprobado: modo producción, clave ficticia presente (oculta). ECO pregunta qué harías si una clave se hubiera publicado.") :
                new(false, "El arranque no reconoció los parámetros requeridos.", false);
        }

        private LabResult Finish()
        {
            string oldPrivate = Read(".env");
            if (oldPrivate != "CLAVE_LAB=" + PrivateToken + "\n" && oldPrivate != "CLAVE_LAB=MARCADOR-ROTADO-FICTICIO-05\n")
                return new(false, "No se encontró el marcador ficticio esperado. No se modificará el archivo privado.", false);
            File.WriteAllText(Path.Combine(_repo, ".env"), "CLAVE_LAB=MARCADOR-ROTADO-FICTICIO-05\n", new UTF8Encoding(false));
            File.WriteAllText(Path.Combine(_root, "README.md"), "# Día 5 · Configuración y secretos\n\nModo público documentado en config.public.\nPlantilla .env.example sin valores privados.\nGit confirmó que .env está ignorado y no rastreado.\nEl arranque validó la presencia sin imprimirla.\nRotación ficticia completada: en un incidente real, revoca el valor antiguo y revisa historial y registros.\n");
            return Save(8, "Valor ficticio rotado. Evidencia: day05/README.md. No se trató ninguna credencial real.");
        }

        private string Read(string name) => File.Exists(Path.Combine(_repo, name)) ? File.ReadAllText(Path.Combine(_repo, name)) : "";

        private LabResult Write(string name, string content, int next, string output)
        {
            File.WriteAllText(Path.Combine(_repo, name), content, new UTF8Encoding(false));
            return Save(next, output);
        }

        private LabResult Save(int step, string output)
        {
            if (_step != step) File.WriteAllText(Path.Combine(_root, "paso.txt"), step.ToString(CultureInfo.InvariantCulture));
            _step = step;
            return new(true, output, step == 8);
        }
    }
}
