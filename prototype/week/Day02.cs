using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

internal static class Day02
{
    internal static MissionSpec Spec => new(
        "Las raíces del camino",
        "Terminal, procesos y rutas",
        "Bajo la madera mineralizada late una señal del fuselaje. ECO: «En la pantalla aparece el nombre del archivo, pero el terminal no está en la carpeta correcta. Una tarea de telemetría todavía lo tiene abierto».",
        "La terminal muestra texto; el shell interpreta órdenes y arranca programas. El directorio actual no es el lugar donde vive el programa: es el punto desde el que resuelves rutas relativas. `pwd` lo muestra, `ls` lista el contenido y `cd` cambia de directorio. Una ruta absoluta empieza en la raíz (en este laboratorio, /); una relativa parte del directorio actual. `.` indica el directorio actual y `..` su padre. En PowerShell puedes usar Get-Location, Get-ChildItem y Set-Location; Windows usa normalmente unidades como C:.\n\nUn proceso es una instancia en ejecución; su PID no es el nombre del programa. Un proceso puede tener un archivo abierto sin consumir CPU. No cierres procesos desconocidos. Aquí, `ps` enseña solo el proceso del juego y su tarea de laboratorio; `liberar eco-telemetria` solicita que la tarea cierre su propio archivo, sin matar ningún proceso. `cat` lee el archivo; `encontrar` hace una búsqueda restringida del ejercicio. Si la ruta existe pero la lectura falla, diferencia «bloqueado» de «no encontrado».",
        "Localiza telemetria.log sin salir de la consola. Identifica y libera el bloqueo, léelo con ruta absoluta y vuelve a leerlo usando una ruta relativa desde /cabina. Registra el código hallado.",
        new[] {
            "Empieza con pwd y ls. encontrar telemetria.log busca dentro del laboratorio; no en tu equipo.",
            "Lee con cat y la ruta completa obtenida. Si está ocupado, ps identifica al responsable y liberar pide el cierre solo a esa tarea.",
            "Desde /cabina, sube un nivel con .. en la ruta relativa. Cuando lo hayas leído por ambas vías, registrar toma el código que figura en el archivo."
        },
        "«Registrado», dice ECO. El archivo señala una placa metálica encajada entre los cables de la cabina. El siguiente fragmento no se abre desde aquí.");

    internal static ILab Open(string root) => new TerminalLab(root);

    private sealed class TerminalLab : ILab, IDisposable
    {
        private const string Telemetry = "/fuselaje/sensores/telemetria.log";
        private const string Signal = "ALBA-624";
        private const string Worker = "eco-telemetria";
        private readonly string _artifact;
        private readonly string _telemetry;
        private readonly List<string> _log = new();
        private string _cwd = "/";
        private FileStream _held;
        private bool _identified, _absolute, _relative, _landed, _done;

        internal TerminalLab(string root)
        {
            _artifact = Path.Combine(root, "day02");
            EnsureDirectory(_artifact);
            EnsureDirectory(Path.Combine(_artifact, "cabina"));
            EnsureDirectory(Path.Combine(_artifact, "fuselaje"));
            EnsureDirectory(Path.Combine(_artifact, "fuselaje", "sensores"));
            _telemetry = Path.Combine(_artifact, "fuselaje", "sensores", "telemetria.log");
            WriteOwned(_telemetry, $"MARCA DE TELEMETRÍA: {Signal}\nSubsistema: navegación del fuselaje\nOrigen: nodo sensores · Destino: cabina\n");
            _held = new FileStream(_telemetry, FileMode.Open, FileAccess.Read, FileShare.None);
        }

        public LabResult Execute(string input)
        {
            string cmd = (input ?? "").Trim();
            if (cmd.Length > 240) return No("La orden supera el límite de esta consola.");
            if (_done) return new(true, "Las evidencias ya están registradas.", true);
            var sep = cmd.IndexOf(' ');
            string verb = (sep < 0 ? cmd : cmd[..sep]).ToLowerInvariant();
            string arg = sep < 0 ? "" : cmd[(sep + 1)..].Trim();
            try
            {
                switch (verb)
                {
                    case "help" or "ayuda":
                        return Yes("pwd · ls [ruta] · cd <ruta> · encontrar telemetria.log · cat <ruta> · ps · liberar <tarea> · registrar <código>\nLa raíz / representa solo la consola del juego.");
                    case "pwd" when arg.Length == 0:
                        return Yes(_cwd);
                    case "ls":
                    {
                        var dir = arg.Length == 0 ? _cwd : Resolve(arg);
                        return Listing(dir) is string listing ? Yes(listing) : No("No es un directorio del laboratorio.");
                    }
                    case "cd":
                    {
                        var dir = Resolve(arg);
                        if (Listing(dir) is null) return No("No es un directorio del laboratorio.");
                        _cwd = dir;
                        return Record(cmd, _cwd);
                    }
                    case "encontrar" when arg == "telemetria.log":
                        return Record(cmd, Telemetry);
                    case "ps" when arg.Length == 0:
                        _identified = true;
                        return Record(cmd, $"PID {Environment.ProcessId} · proceso de FDE Game\nTarea propia: {Worker} · " +
                            (_held is null ? "archivo liberado" : $"posee el descriptor de {Telemetry} en modo exclusivo"));
                    case "liberar" when arg == Worker:
                        if (!_identified) return No("Usa ps para identificar la tarea que tiene abierto el archivo.");
                        Dispose();
                        return Record(cmd, "La tarea cerró su descriptor; no se ha detenido ningún proceso.");
                    case "cat":
                        if (Resolve(arg) != Telemetry) return No("Archivo no encontrado en esa ruta del laboratorio.");
                        if (_held is not null) return No($"El archivo existe, pero está ocupado por una tarea. Investiga con ps.");
                        EnsureRegularFile(_telemetry);
                        string data = File.ReadAllText(_telemetry, Encoding.UTF8).TrimEnd();
                        if (!data.Contains(Signal, StringComparison.Ordinal)) return No("La telemetría cambió. Reinicia el laboratorio antes de registrar.");
                        if (arg.StartsWith('/')) _absolute = true;
                        else if (_cwd == "/cabina") _relative = true;
                        _landed = true;
                        return Record(cmd, data);
                    case "registrar":
                        if (!_identified || _held is not null || !_absolute || !_relative || !_landed)
                            return No("Aún faltan la comprobación del proceso y las dos lecturas: una absoluta y una relativa desde /cabina.");
                        if (!string.Equals(arg, Signal, StringComparison.OrdinalIgnoreCase))
                            return No("Ese código no coincide con la marca de telemetría. Vuelve a leer el archivo.");
                        string evidence = Path.Combine(_artifact, "rutas.md");
                        WriteOwned(evidence, "# Día 2 · Diagnóstico de rutas\n\n" +
                            "- Lectura absoluta: `" + Telemetry + "`.\n" +
                            "- Lectura relativa desde `/cabina`: `../fuselaje/sensores/telemetria.log`.\n" +
                            "- Causa: un descriptor exclusivo de la tarea de laboratorio; se cerró sin matar el proceso.\n" +
                            "- Marca verificada: `" + Signal + "`.\n\n## Registro\n\n" +
                            string.Join("\n", _log.Select(line => "- " + line)) + "\n");
                        _done = true;
                        return new(true, "Telemetría recuperada: dos rutas, un mismo archivo. Evidencia: day02/rutas.md.", true);
                    default:
                        return No("Orden desconocida o incompleta. Usa help para consultar las acciones de esta consola.");
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                return No("Operación de laboratorio rechazada. Comprueba el acceso a la partida y vuelve a intentarlo.");
            }
        }

        private string Resolve(string raw)
        {
            if (string.IsNullOrEmpty(raw) || raw.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '/' or '.' or '-' or '_'))) return null;
            var segments = new List<string>(raw.StartsWith('/') ? Array.Empty<string>() : _cwd.Split('/', StringSplitOptions.RemoveEmptyEntries));
            foreach (var piece in raw.Split('/', StringSplitOptions.RemoveEmptyEntries))
            {
                if (piece == ".") continue;
                if (piece == "..")
                {
                    if (segments.Count == 0) return null;
                    segments.RemoveAt(segments.Count - 1);
                    continue;
                }
                segments.Add(piece);
            }
            return "/" + string.Join("/", segments);
        }

        private static string Listing(string path) => path switch
        {
            "/" => "cabina/  fuselaje/",
            "/cabina" => "(sin archivos de telemetría)",
            "/fuselaje" => "sensores/",
            "/fuselaje/sensores" => "telemetria.log",
            _ => null
        };

        private LabResult Record(string cmd, string text)
        {
            if (_log.Count < 50) _log.Add("`" + cmd.Replace("`", "'") + "` → " + text.Replace("\n", " / "));
            return Yes(text);
        }
        private static LabResult Yes(string s) => new(true, s, false);
        private static LabResult No(string s) => new(false, s, false);

        private static void EnsureDirectory(string path)
        {
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) throw new IOException("Directorio enlazado no permitido.");
        }

        private static void EnsureRegularFile(string path)
        {
            var attrs = File.GetAttributes(path);
            if ((attrs & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0) throw new IOException("Archivo enlazado no permitido.");
        }

        private static void WriteOwned(string path, string body)
        {
            if (File.Exists(path)) EnsureRegularFile(path);
            File.WriteAllText(path, body, new UTF8Encoding(false));
        }

        public void Dispose()
        {
            _held?.Dispose();
            _held = null;
        }
    }
}
