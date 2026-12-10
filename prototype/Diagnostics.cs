#nullable enable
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

internal static class Diagnostics
{
    internal enum State { Ready = 1, NotFound, Incomplete, Failed }
    internal sealed record Result(string Tool, string Command, State Status, string Output, string Next);
    private sealed record Command(string File, string[] Args, string Display);
    private sealed record Execution(bool Found, int? Code, string Output);
    private static readonly Regex Sdk = new(@"(?m)^([0-9]+\.[0-9]+\.[0-9]+(?:-[A-Za-z0-9.\-]+)?) +\[");
    private static readonly Regex Python = new(@"(?m)^Python (3\.[0-9]+\.[0-9]+[A-Za-z0-9.\-]*)\s*$");
    private static readonly Regex Sql = new(@"(?m)^([0-9]+\.[0-9]+\.[0-9]+(?:\.[0-9]+)?)\|42\s*$");

    internal static async Task<Result[]> RunAsync()
    {
        var python = OperatingSystem.IsWindows()
            ? new[] { new Command("py", new[] {"-3"}, "py -3"), new Command("python", Array.Empty<string>(), "python") }
            : new[] { new Command("python3", Array.Empty<string>(), "python3"), new Command("python", Array.Empty<string>(), "python") };
        return await Task.WhenAll(CheckDotnet(), CheckSql(python), CheckPython(python)).ConfigureAwait(false);
    }

    private static async Task<Result> CheckDotnet()
    {
        const string cmd = "dotnet --list-sdks";
        var e = await Execute("dotnet", new[] {"--list-sdks"}).ConfigureAwait(false);
        var versions = Sdk.Matches(e.Output).Select(m => m.Groups[1].Value).Distinct().ToArray();
        if (!e.Found) return Missing("C# / .NET", cmd, "Comprueba si dotnet está instalado y si su carpeta está en PATH.");
        if (e.Code != 0) return Failed("C# / .NET", cmd, e);
        if (versions.Length == 0) return new("C# / .NET", cmd, State.Incomplete, "No se detectó ningún SDK.", "Instala o selecciona un SDK compatible; el runtime por sí solo no compila.");
        return new("C# / .NET", cmd, State.Ready, "SDK: " + string.Join(", ", versions), "Comprueba qué SDK necesita el proyecto; detectar uno no demuestra que compile.");
    }

    private static async Task<Result> CheckPython(Command[] commands)
    {
        Result? failure = null;
        foreach (var c in commands)
        {
            string cmd = c.Display + " -I -S --version";
            var e = await Execute(c.File, c.Args.Concat(new[] {"-I", "-S", "--version"})).ConfigureAwait(false);
            if (!e.Found) continue;
            var m = Python.Match(e.Output);
            if (e.Code == 0 && m.Success)
                return new("Python", cmd, State.Ready, "Python " + m.Groups[1].Value, "Compara esa versión con la que pide el proyecto.");
            failure = Failed("Python", cmd, e);
        }
        return failure ?? Missing("Python", string.Join(" / ", commands.Select(c => c.Display)), "Comprueba instalación, PATH o el lanzador de Python 3.");
    }

    private static async Task<Result> CheckSql(Command[] commands)
    {
        const string sql = "SELECT sqlite_version(), 6 * 7;";
        string cleanInit = OperatingSystem.IsWindows() ? "NUL" : "/dev/null";
        string native = $"sqlite3 -batch -init {cleanInit} :memory: \"{sql}\"";
        var e = await Execute("sqlite3", new[] {"-batch", "-init", cleanInit, ":memory:", sql}).ConfigureAwait(false);
        var match = Sql.Match(e.Output);
        if (e.Code == 0 && match.Success) return SqlOk(native, match);
        Result? failure = e.Found ? Failed("SQL / SQLite", native, e) : null;
        const string script = "import sqlite3; c=sqlite3.connect(':memory:'); v,n=c.execute('SELECT sqlite_version(), 6 * 7;').fetchone(); print(f'{v}|{n}')";
        foreach (var c in commands)
        {
            string instruction = c.Display + " -I -S -c \"" + script + "\"";
            var fallback = await Execute(c.File, c.Args.Concat(new[] {"-I", "-S", "-c", script})).ConfigureAwait(false);
            if (!fallback.Found) continue;
            match = Sql.Match(fallback.Output);
            if (fallback.Code == 0 && match.Success) return SqlOk(instruction, match);
            failure ??= Failed("SQL / SQLite", instruction, fallback);
        }
        return failure ?? Missing("SQL / SQLite", "sqlite3 / módulo sqlite3 de Python", "No se detectó un motor disponible por estas vías. Verifica SQLite o el módulo estándar de Python.");
    }

    private static Result SqlOk(string command, Match match) => new("SQL / SQLite", command, State.Ready,
        "SQLite " + match.Groups[1].Value + "; SELECT devolvió 42.", "La consulta local funcionó. No demuestra conexión con un servidor SQL externo.");
    private static Result Missing(string tool, string cmd, string next) => new(tool, cmd, State.NotFound,
        "No se encontró un ejecutable permitido en PATH; esto no prueba que no esté instalado.", next);
    private static Result Failed(string tool, string cmd, Execution e) => new(tool, cmd, State.Failed,
        e.Code is null ? "El ejecutable no terminó o no se pudo iniciar." : $"Salida no válida para la prueba (código {e.Code}).",
        "Repite el comando fijo en tu terminal y revisa el error antes de cambiar la configuración.");

    private static string? OnPath(string name)
    {
        var suffix = OperatingSystem.IsWindows() ? ".exe" : "";
        foreach (string part in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
        {
            string dir = part.Trim().Trim('"');
            if (!Path.IsPathFullyQualified(dir)) continue;
            if (OperatingSystem.IsWindows() && dir.EndsWith("WindowsApps", StringComparison.OrdinalIgnoreCase)) continue;
            string file = Path.Combine(dir, name + suffix);
            if (File.Exists(file)) return file;
        }
        return null;
    }

    private static async Task<Execution> Execute(string name, IEnumerable<string> args)
    {
        string? executable = OnPath(name);
        if (executable is null) return new(false, null, "");
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(4));
        using var process = new Process();
        process.StartInfo = new ProcessStartInfo(executable)
        {
            UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true,
            WorkingDirectory = Path.GetTempPath()
        };
        process.StartInfo.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
        foreach (string arg in args) process.StartInfo.ArgumentList.Add(arg);
        try
        {
            if (!process.Start()) return new(true, null, "");
            var stdout = ReadBounded(process.StandardOutput, limit.Token);
            var stderr = ReadBounded(process.StandardError, limit.Token);
            await Task.WhenAll(process.WaitForExitAsync(limit.Token), stdout, stderr).ConfigureAwait(false);
            return new(true, process.ExitCode, (await stdout.ConfigureAwait(false)) + "\n" + (await stderr.ConfigureAwait(false)));
        }
        catch (OperationCanceledException)
        {
            try { if (!process.HasExited) process.Kill(entireProcessTree: true); }
            catch (Exception ex) when (ex is InvalidOperationException or Win32Exception) { }
            return new(true, null, "");
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or IOException)
        {
            return new(true, null, "");
        }
    }

    private static async Task<string> ReadBounded(StreamReader source, CancellationToken token)
    {
        var buffer = new char[1024];
        var text = new StringBuilder();
        int n;
        while ((n = await source.ReadAsync(buffer.AsMemory(), token).ConfigureAwait(false)) != 0)
            if (text.Length < 8192) text.Append(buffer, 0, Math.Min(n, 8192 - text.Length));
        return text.ToString();
    }
}
