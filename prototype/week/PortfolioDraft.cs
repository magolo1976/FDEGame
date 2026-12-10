#nullable enable
using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

internal static class PortfolioDraft
{
    private static readonly UTF8Encoding Utf8 = new(false, true);
    private static readonly Regex PostPath = new(
        @"^/(?:posts/[a-zA-Z0-9._~\-]{3,400}|pulse/[a-zA-Z0-9._~\-]{3,400}|feed/update/urn:li:(?:activity|ugcPost|share):[0-9]{6,30})/?$",
        RegexOptions.CultureInvariant);

    internal static string Build(string language)
    {
        bool english = language.Equals("en", StringComparison.OrdinalIgnoreCase) ||
                       language.StartsWith("en-", StringComparison.OrdinalIgnoreCase);
        return english ? English : Spanish;
    }

    internal static bool Save(string root, string spanish, string english, string? linkedinUrl, out string message)
    {
        if (!ValidText(spanish) || !ValidText(english))
        {
            message = "Escribe un borrador no vacío en ambos idiomas (máximo 24 000 caracteres cada uno).";
            return false;
        }
        string? link = null;
        if (!string.IsNullOrWhiteSpace(linkedinUrl) && !TryPublicLink(linkedinUrl.Trim(), out link))
        {
            message = "Usa un enlace HTTPS de LinkedIn a una publicación o artículo, o deja ese campo vacío.";
            return false;
        }

        string? portfolio = null;
        string? pendingSuffix = null;
        try
        {
            if (string.IsNullOrWhiteSpace(root) || !Path.IsPathFullyQualified(root))
            {
                message = "No se encontró la carpeta local del recorrido.";
                return false;
            }
            portfolio = Path.Combine(Path.GetFullPath(root), "portfolio");
            Directory.CreateDirectory(portfolio);
            if ((File.GetAttributes(portfolio) & FileAttributes.ReparsePoint) != 0)
            {
                message = "La carpeta de portafolio apunta a otra ubicación. No se guardó ningún archivo.";
                return false;
            }

            string[] names = {"semana-01-es.md", "semana-01-en.md", "estado.md"};
            foreach (string name in names)
            {
                string destination = Path.Combine(portfolio, name);
                if (Directory.Exists(destination) || (File.Exists(destination) &&
                    (File.GetAttributes(destination) & FileAttributes.ReparsePoint) != 0))
                {
                    message = "La carpeta de portafolio contiene un destino no válido. No se guardó ningún archivo.";
                    return false;
                }
            }

            var now = DateTimeOffset.UtcNow;
            pendingSuffix = ".pendiente-" + Guid.NewGuid().ToString("N");
            WriteNew(portfolio, names[0] + pendingSuffix, Stamp(spanish, "> **BORRADOR LOCAL · NO PUBLICADO**"));
            WriteNew(portfolio, names[1] + pendingSuffix, Stamp(english, "> **LOCAL DRAFT · NOT PUBLISHED**"));
            WriteNew(portfolio, names[2] + pendingSuffix,
                "# Estado del borrador\n\n" +
                $"- Guardado local: {now:yyyy-MM-dd HH:mm:ss} UTC.\n" +
                "- Estado de los textos: borrador sin publicar. El juego no envía ni publica nada.\n" +
                "- Los textos contienen solo la edición del jugador, no las bitácoras ni archivos del laboratorio.\n" +
                (link is null ? "- Enlace de referencia: no introducido.\n"
                    : $"- Enlace de referencia introducido manualmente (solo se comprobó su formato):\n  <{link}>\n"));
            // Tras preparar todos los archivos, cada sustitución usa un rename en el mismo directorio.
            foreach (string name in names)
                File.Move(Path.Combine(portfolio, name + pendingSuffix), Path.Combine(portfolio, name), overwrite: true);
            message = "Borradores guardados solo en local: " + portfolio + (link is null ? "." : ". Enlace manual registrado; no se ha visitado ni publicado.");
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            message = "No se pudo guardar el borrador local. Comprueba permisos y espacio disponible.";
            return false;
        }
        finally
        {
            if (portfolio is not null && pendingSuffix is not null)
            {
                foreach (string name in new[] {"semana-01-es.md", "semana-01-en.md", "estado.md"})
                {
                    try { File.Delete(Path.Combine(portfolio, name + pendingSuffix)); }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
                }
            }
        }
    }

    private static bool ValidText(string? value) =>
        !string.IsNullOrWhiteSpace(value) && value.Length <= 24000 && !value.Contains('\0');

    private static string Stamp(string body, string stamp)
    {
        body = body.Trim();
        return body.StartsWith(stamp + "\n", StringComparison.Ordinal) ||
               body.StartsWith(stamp + "\r\n", StringComparison.Ordinal)
            ? body + "\n" : stamp + "\n\n" + body + "\n";
    }

    private static void WriteNew(string directory, string name, string text)
    {
        using var stream = new FileStream(Path.Combine(directory, name), FileMode.CreateNew, FileAccess.Write, FileShare.None);
        byte[] bytes = Utf8.GetBytes(text);
        stream.Write(bytes, 0, bytes.Length);
        stream.Flush(true);
    }

    private static bool TryPublicLink(string value, out string? normalized)
    {
        normalized = null;
        if (value.Length > 1024 || !Uri.TryCreate(value, UriKind.Absolute, out Uri? uri) ||
            uri.Scheme != Uri.UriSchemeHttps || !uri.IsDefaultPort || uri.UserInfo.Length != 0 ||
            (uri.IdnHost != "www.linkedin.com" && uri.IdnHost != "linkedin.com"))
            return false;
        string path = Uri.UnescapeDataString(uri.AbsolutePath);
        if (!PostPath.IsMatch(path)) return false;
        // No conserva parámetros de seguimiento ni fragmentos de una sesión.
        normalized = "https://www.linkedin.com" + path.TrimEnd('/');
        return true;
    }

    private const string Spanish = """
        # Piloto FDE AI Native · Ingeniería de diagnóstico reproducible

        **Título para demo o entrevista:** Del síntoma al diagnóstico, con evidencia reproducible.

        ## Contexto
        Un entorno reproducible debe poder inventariarse, recuperarse y verificarse sin depender de datos privados. En un laboratorio aislado construí y validé [resume lo que realmente terminaste].

        ## Qué hice y cómo lo demostré
        - Inventario de C#/.NET, SQL/SQLite y Python: [qué comprobaste y qué no demuestra esa salida].
        - Terminal, procesos y rutas: [cómo encontraste la evidencia y distinguiste una ruta de un proceso].
        - Python y aislamiento: [cómo verificaste el intérprete y el entorno virtual].
        - Git: cambios pequeños y recuperación: [qué cambio comparaste y qué restauraste].
        - Configuración y secretos ficticios: [qué quedó en la plantilla pública y cómo verificaste el archivo privado].
        - Reproducción y evaluación: [resultado reproducido, problema nuevo diagnosticado y limitaciones].

        ## Guion breve
        **Situación → diagnóstico → intervención → prueba.** Muestra un artefacto limpio y una comprobación que otra persona pueda repetir. Explica una decisión y un límite; no conviertas la demo en una lista de herramientas.

        ## Borrador para compartir (revisión manual)
        [Problema en una frase] · [Acción y evidencia concretas] · [Aprendizaje y siguiente paso].

        Antes de compartir, sustituye los corchetes, confirma los resultados, revisa qué permisos tendrían los receptores y elimina rutas, nombres, registros y cualquier dato sensible. No adjuntes bitácoras de la partida. Presenta esto como un piloto, no como una certificación ni como experiencia en producción.
        """;

    private const string English = """
        # FDE AI Native pilot · Reproducible diagnostic engineering

        **Demo or interview title:** From symptom to diagnosis, with reproducible evidence.

        ## Context
        A reproducible environment should be auditable, recoverable, and verifiable without relying on private data. In an isolated lab I built and validated [summarize the work you actually completed].

        ## What I did and how I verified it
        - C#/.NET, SQL/SQLite, and Python inventory: [what you checked and what the output cannot prove].
        - Terminal, processes, and paths: [how you found the evidence and distinguished a path from a process].
        - Python and isolation: [how you verified the interpreter and virtual environment].
        - Git: small changes and recovery: [what change you compared and what you restored].
        - Configuration and fictional secrets: [what went into the public template and how you checked the private file].
        - Reproduction and assessment: [what reproduced, what new issue you diagnosed, and what remains uncertain].

        ## Short demo outline
        **Situation → diagnosis → intervention → verification.** Show one clean artifact and one check that somebody else can repeat. Explain a decision and a limitation instead of listing tools.

        ## Shareable draft (manual review)
        [One-sentence problem] · [Specific action and evidence] · [What you learned and what comes next].

        Before sharing, replace the brackets, verify the results, review the audience and permissions, and remove paths, names, logs, or sensitive data. Do not attach raw game records. Present it as a pilot, not a credential or production experience.
        """;
}
