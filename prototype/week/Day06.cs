#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

internal static class Day06
{
    internal static MissionSpec Spec => new(
        "La prueba del núcleo", "Laboratorio · Entorno reproducible y diagnóstico",
        "El módulo de calibración tiene energía, pero ECO no puede repetir un arranque fiable. Pide una réplica que funcione sin depender de tu sesión.",
        "Un chequeo que funciona en tu sesión todavía no es reproducible. Separa el programa de su perfil, declara las versiones mínimas, usa rutas de trabajo explícitas y documenta cada paso. Este núcleo usa Python 3.8+ sin paquetes de terceros y Git 2.23+ para conservar una revisión. El perfil de ejemplo no tiene secretos y el diagnóstico devuelve un código de salida distinto de cero ante un perfil inválido.\n\nLa prueba principal se repite copiando solo programa y perfil a una carpeta limpia. Se comparan tanto el resultado como la huella de los archivos. Esta es una réplica controlada en este equipo: no demuestra compatibilidad con otro sistema operativo o una instalación nueva. El caso negativo debe fallar por el motivo esperado, no por una ruta rota.",
        "Integra el diagnóstico y deja un repositorio que otro jugador pueda reproducir. Empieza por `estado`. Usa `ayuda` para ver qué operaciones admite el terminal.",
        new[] { "Comprueba versiones antes de configurar. El perfil demo contiene solo valores públicos del laboratorio.", "Un README útil permite repetir exactamente el mismo diagnóstico. Pruébalo también desde una carpeta que no tenga tu copia de trabajo.", "No cierres con solo una salida correcta: conserva el resultado del caso negativo y una revisión local con Git." },
        "La réplica devuelve el mismo patrón. ECO oye una señal proveniente de una formación rocosa. En el suelo brilla un disco de piedra y metal.");

    internal static ILab Open(string root) => new KernelLab(root);
}

internal sealed class KernelLab : ILab
{
    private readonly KernelFiles _fs;
    internal KernelLab(string root)
    {
        _fs = new KernelFiles(root, "day06");
        _fs.Ensure("diagnose.py", KernelFiles.Script);
        _fs.Ensure(".gitignore", ".env\n.env.*\n!.env.example\n");
    }

    public LabResult Execute(string input)
    {
        try
        {
            switch (KernelFiles.Normalize(input))
            {
                case "ayuda": case "help":
                    return new(true, "estado · versiones · perfil demo · documentar · probar · reproducir · registrar · cerrar", false);
                case "estado":
                    return new(true, _fs.Status(), false);
                case "versiones":
                    var versions = _fs.Versions();
                    if (versions.ok) _fs.Write("versiones.txt", versions.detail + "\n");
                    return new(versions.ok, versions.detail, false);
                case "perfil demo":
                    if (!_fs.Has("versiones.txt")) return Nope("Primero confirma los requisitos con versiones.");
                    if (!_fs.Has("perfil.json")) _fs.Write("perfil.json", KernelFiles.Profile);
                    return new(true, "Perfil de ejemplo creado, sin credenciales.", false);
                case "documentar":
                    if (!_fs.Has("perfil.json")) return Nope("Primero prepara el perfil para saber qué documentar.");
                    _fs.Write("README.md", KernelFiles.Readme + _fs.PriorEvidence(5));
                    return new(true, "README.md documenta requisitos, ejecución, salida y límites.", false);
                case "probar":
                    if (!_fs.Has("perfil.json")) return Nope("Falta el perfil. No se puede afirmar que el núcleo arranque.");
                    return ToResult(_fs.Baseline(), false);
                case "reproducir":
                    if (!_fs.Has("README.md") || !_fs.Has("local.txt")) return Nope("Deja las instrucciones y prueba primero la copia de trabajo.");
                    return ToResult(_fs.Replicate("reproduccion.txt"), false);
                case "registrar":
                    if (!_fs.Has("reproduccion.txt")) return Nope("Falta una réplica y un caso negativo verificados.");
                    return ToResult(_fs.Commit("Nucleo de diagnostico 0.1", "versiones.txt", "local.txt", "reproduccion.txt"), false);
                case "cerrar":
                    if (!_fs.Has("revision.txt") || !_fs.Has("reproduccion.txt"))
                        return Nope("Falta la evidencia de reproducción o la revisión Git.");
                    return new(true, "Núcleo reproducible 0.1 guardado con bitácora, pruebas y revisión Git local. La réplica no sustituye otra máquina.", true);
                default: return Nope("Operación fuera de este laboratorio. Consulta ayuda.");
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        { return Nope("No pude completar la operación local (" + ex.GetType().Name + "). Comprueba el espacio de trabajo y reintenta."); }
    }
    private static LabResult Nope(string text) => new(false, text, false);
    private static LabResult ToResult((bool ok, string detail) result, bool done) => new(result.ok, result.detail, done && result.ok);
}

internal sealed class KernelFiles
{
    internal const string Profile = "{\"schema\": 1, \"mode\": \"demo\", \"encoding\": \"utf-8\"}\n";
    internal const string FaultProfile = "{\"schema\": 2, \"mode\": \"demo\", \"encoding\": \"utf-8\"}\n";
    internal const string Report = "DIAGNOSTICO OK: schema=1 modo=demo codificacion=utf-8";
    internal const string Fault = "CONFIG: version de perfil no compatible (se requiere schema=1).";
    internal const string Script = """
        import json
        import sys
        from pathlib import Path

        def main():
            if sys.version_info < (3, 8):
                print("ENTORNO: se requiere Python 3.8 o superior.")
                return 3
            try:
                profile = json.loads(Path(__file__).with_name("perfil.json").read_text(encoding="utf-8"))
            except (OSError, ValueError):
                print("CONFIG: falta el perfil o no es JSON legible.")
                return 2
            if type(profile) is not dict or set(profile) != {"schema", "mode", "encoding"} or type(profile.get("schema")) is not int:
                print("CONFIG: estructura de perfil inesperada.")
                return 2
            if profile["schema"] != 1:
                print("CONFIG: version de perfil no compatible (se requiere schema=1).")
                return 2
            if profile["mode"] != "demo" or profile["encoding"] != "utf-8":
                print("CONFIG: solo se admite el perfil publico demo en UTF-8.")
                return 2
            print("DIAGNOSTICO OK: schema=1 modo=demo codificacion=utf-8")
            return 0

        if __name__ == "__main__":
            sys.exit(main())
        """ + "\n";
    internal const string Readme = """
        # Núcleo de diagnóstico · FDE Game 0.1

        Requisitos: Python 3.8 o posterior y Git 2.23 o posterior para revisar el historial.
        No hay dependencias de terceros ni se requiere red. El perfil de
        demostración contiene solo datos públicos y los .env no se versionan.

        1. Copia diagnose.py y perfil.json en una carpeta nueva.
        2. Abre esa carpeta en la terminal.
        3. Ejecuta python3 -I -S diagnose.py (en Windows: py -3 -I -S diagnose.py).
        4. Comprueba que la salida empiece por DIAGNOSTICO OK y que el código sea 0.
        5. Como control, prueba una copia aparte del perfil con schema 2: debe
           devolver el diagnóstico CONFIG y código 2. Restaura la copia válida.

        No demuestra compatibilidad con otro sistema operativo, disponibilidad
        de SDK externos ni conexión con servicios. No añadas credenciales.
        """ + "\n";

    internal string Root { get; }
    internal KernelFiles(string root, string day)
    {
        Root = Path.GetFullPath(Path.Combine(root, day));
        SafeDirectory(Root);
    }

    private static void SafeDirectory(string path)
    {
        if (Directory.Exists(path) && File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint))
            throw new IOException("No se permiten enlaces en el laboratorio.");
        Directory.CreateDirectory(path);
    }

    private static string Child(string dir, string name)
    {
        var path = Path.Combine(dir, name);
        if ((File.Exists(path) || Directory.Exists(path)) && File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint))
            throw new IOException("No se permiten enlaces en el laboratorio.");
        return path;
    }

    internal string Read(string name) => File.ReadAllText(Child(Root, name));
    internal bool Has(string name) => File.Exists(Child(Root, name));
    internal void Ensure(string name, string content) { if (!Has(name)) Write(name, content); }
    internal void Write(string name, string content) => File.WriteAllText(Child(Root, name), content, new UTF8Encoding(false));

    internal static string Normalize(string input) =>
        string.Join(" ", (input ?? "").Trim().ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    internal string Status() => "Carpeta: " + Path.GetFileName(Root) + "/\n  " +
        string.Join(" · ", new[] { "diagnose.py", "perfil.json", "README.md", "local.txt", "reproduccion.txt", "revision.txt" }
            .Where(Has)) + (Has("perfil.json") ? "\nPerfil: " + Read("perfil.json").Trim() : "\nNo existe el perfil.");
    
    internal string PriorEvidence(int through)
    {
        string parent = Directory.GetParent(Root)!.FullName;
        var evidenceDir = Child(parent, "evidence");
        if (!Directory.Exists(evidenceDir)) return "";
        var days = Enumerable.Range(1, through)
            .Where(day => File.Exists(Child(evidenceDir, $"day-{day:00}.md")))
            .Select(day => $"Día {day}: evidencia guardada en la bitácora general.").ToArray();
        return days.Length == 0 ? "" : "\n## Evidencias previas\n\n- " + string.Join("\n- ", days) + "\n";
    }

    internal (bool ok, string detail) Versions()
    {
        var py = Python(Root, "--version");
        var git = Git("--version");
        var match = System.Text.RegularExpressions.Regex.Match(py.Text, @"Python ([0-9]+)\.([0-9]+)\.[0-9]+");
        bool valid = py.Code == 0 && match.Success && int.TryParse(match.Groups[1].Value, out var major)
            && int.TryParse(match.Groups[2].Value, out var minor) && (major > 3 || (major == 3 && minor >= 8));
        var gitMatch = System.Text.RegularExpressions.Regex.Match(git.Text, @"git version ([0-9]+)\.([0-9]+)");
        bool gitValid = git.Code == 0 && gitMatch.Success && int.TryParse(gitMatch.Groups[1].Value, out var gitMajor)
            && int.TryParse(gitMatch.Groups[2].Value, out var gitMinor) && (gitMajor > 2 || (gitMajor == 2 && gitMinor >= 23));
        return (valid && gitValid, (valid ? py.Text : "No se detectó Python 3.8+ en PATH.") +
            "\n" + (gitValid ? git.Text : "No se detectó Git 2.23+ en PATH."));
    }

    internal (bool ok, string detail) Baseline()
    {
        var result = Probe(Root);
        var ok = result.Code == 0 && result.Text == Report;
        if (ok) Write("local.txt", "Código 0\n" + result.Text + "\n");
        return (ok, "Código " + result.Code + " · " + result.Text);
    }

    internal (int Code, string Text) Probe(string dir) =>
        ReadTrustedScript(dir) ? Python(dir, "-I", "-S", "diagnose.py") : (-1, "El programa no coincide con la versión autorizada del laboratorio.");

    private static bool ReadTrustedScript(string dir)
    {
        var path = Child(dir, "diagnose.py");
        return File.Exists(path) && File.ReadAllText(path) == Script;
    }

    internal (bool ok, string detail) Replicate(string evidence)
    {
        string clean = Child(Root, "replica-" + Guid.NewGuid().ToString("N"));
        SafeDirectory(clean);
        File.Copy(Child(Root, "diagnose.py"), Child(clean, "diagnose.py"));
        File.Copy(Child(Root, "perfil.json"), Child(clean, "perfil.json"));
        var local = Probe(Root);
        var copy = Probe(clean);
        var same = Fingerprint(Root) == Fingerprint(clean);
        File.WriteAllText(Child(clean, "perfil.json"), FaultProfile, new UTF8Encoding(false));
        var negative = Probe(clean);
        bool ran = local.Code == 0 && copy.Code == 0 && local.Text == Report && copy.Text == local.Text && same;
        bool negativeOk = negative.Code == 2 && negative.Text == Fault;
        if (!ran || !negativeOk)
            return (false, $"Réplica no verificada: local={local.Code}, copia={copy.Code}, negativo={negative.Code}, huella igual={same}.");
        File.WriteAllText(Child(clean, "perfil.json"), Profile, new UTF8Encoding(false));
        if (Probe(clean) != copy || Fingerprint(Root) != Fingerprint(clean))
            return (false, "El perfil restaurado no reproduce la salida o la huella.");
        string detail = $"Copia limpia {Path.GetFileName(clean)}: {copy.Text}\nCaso negativo: código 2, {negative.Text}\nPerfil restaurado y vuelta a código 0. SHA-256 igual: {Fingerprint(clean)}";
        Write(evidence, detail + "\n");
        return (true, detail);
    }

    private static string Fingerprint(string dir)
    {
        byte[] source = File.ReadAllBytes(Child(dir, "diagnose.py"));
        byte[] conf = File.ReadAllBytes(Child(dir, "perfil.json"));
        return Convert.ToHexString(SHA256.HashData(source.Concat(new byte[] { 0 }).Concat(conf).ToArray()));
    }

    internal (int Code, string Text) Git(params string[] args) =>
        Run(Root, "git", new[] {"-c", "core.hooksPath=" + Path.Combine(Root, ".hooks-disabled-" + Guid.NewGuid().ToString("N")),
            "-c", "core.fsmonitor=false", "-c", "commit.gpgsign=false", "-c", "user.name=FDE Game", "-c", "user.email=terminal@fde.invalid"}
            .Concat(args).ToArray(), true);

    internal (bool ok, string detail) Commit(string message, params string[] evidence)
    {
        var gitDir = Child(Root, ".git");
        if (!Directory.Exists(gitDir))
        {
            if (File.Exists(gitDir)) return (false, "El laboratorio no admite repositorios vinculados.");
            var init = Git("init", "--quiet", "--template=");
            if (init.Code != 0) return (false, "Git no pudo inicializar el repositorio local.");
        }
        var add = Git(new[] { "add", "--", "diagnose.py", "perfil.json", ".gitignore", "README.md" }.Concat(evidence).ToArray());
        if (add.Code != 0) return (false, "Git no pudo indexar la evidencia.");
        var diff = Git("diff", "--cached", "--quiet");
        if (diff.Code is not (0 or 1)) return (false, "No se pudo verificar el índice Git del laboratorio.");
        if (diff.Code == 1 && Git("commit", "--quiet", "-m", message).Code != 0)
            return (false, "Git no pudo registrar los cambios.");
        var revision = Git("log", "-3", "--format=%h %s");
        if (revision.Code != 0 || revision.Text.Length == 0) return (false, "Git no devolvió una revisión válida.");
        Write("revision.txt", revision.Text + "\n");
        return (true, "Historial Git local (sin remotos):\n" + revision.Text);
    }

    private static (int Code, string Text) Python(string dir, params string[] args)
    {
        var candidates = OperatingSystem.IsWindows() ? new[] { "py", "python" } : new[] { "python3", "python" };
        foreach (var bin in candidates)
        {
            var verdict = Run(dir, bin, (bin == "py" ? new[] { "-3" }.Concat(args).ToArray() : args), false);
            if (verdict.Code != -127) return verdict;
        }
        return (-127, "No se encontró Python en PATH.");
    }

    private static (int Code, string Text) Run(string dir, string name, string[] args, bool git)
    {
        var suffix = OperatingSystem.IsWindows() ? ".exe" : "";
        var executable = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator)
            .Select(s => s.Trim().Trim('"')).Where(Path.IsPathFullyQualified)
            .Where(s => !s.TrimEnd(Path.DirectorySeparatorChar).EndsWith("WindowsApps", StringComparison.OrdinalIgnoreCase))
            .Select(s => Path.Combine(s, name + suffix)).FirstOrDefault(File.Exists);
        if (executable is null) return (-127, name + " no encontrado en PATH.");
        using var p = new Process();
        p.StartInfo = new(executable) { WorkingDirectory = dir, CreateNoWindow = true,
            UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        if (git)
        {
            foreach (var key in p.StartInfo.Environment.Keys.Where(k => k.StartsWith("GIT_", StringComparison.OrdinalIgnoreCase)).ToArray())
                p.StartInfo.Environment.Remove(key);
            var fixedGitDir = Child(dir, ".git");
            p.StartInfo.Environment["GIT_DIR"] = fixedGitDir;
            p.StartInfo.Environment["GIT_WORK_TREE"] = dir;
            p.StartInfo.Environment["GIT_CONFIG_NOSYSTEM"] = "1";
            p.StartInfo.Environment["GIT_CONFIG_GLOBAL"] = Child(dir, ".gitconfig-empty");
            p.StartInfo.Environment["GIT_TERMINAL_PROMPT"] = "0";
            p.StartInfo.Environment["GIT_ATTR_NOSYSTEM"] = "1";
        }
        foreach (var arg in args) p.StartInfo.ArgumentList.Add(arg);
        try
        {
            if (!p.Start()) return (-1, "No se pudo iniciar " + name + ".");
            Task<string> stdout = Drain(p.StandardOutput), stderr = Drain(p.StandardError);
            if (!p.WaitForExit(3500) || !Task.WaitAll(new Task[] { stdout, stderr }, 500))
            {
                if (!p.HasExited) p.Kill(entireProcessTree: true);
                return (-1, "Tiempo de ejecución agotado.");
            }
            return (p.ExitCode, (stdout.Result + (p.ExitCode == 0 ? "" : stderr.Result)).Trim());
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException or IOException or AggregateException)
        { return (-1, "No se pudo ejecutar " + name + " en el laboratorio."); }
    }

    private static async Task<string> Drain(StreamReader stream)
    {
        var result = new StringBuilder();
        var chars = new char[512];
        int n;
        while ((n = await stream.ReadAsync(chars.AsMemory()).ConfigureAwait(false)) > 0)
            if (result.Length < 4096) result.Append(chars, 0, Math.Min(n, 4096 - result.Length));
        return result.ToString();
    }
}
