#nullable enable
using Godot;
using System;
using System.IO;

/// <summary>Prueba de humo real de los laboratorios 2–7, sin comandos libres ni red.</summary>
public partial class LabSmoke : Node
{
    public bool RunAll()
    {
        string root = ProjectSettings.GlobalizePath("user://smoke-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        Func<string, ILab>[] labs = { Day02.Open, Day03.Open, Day04.Open, Day05.Open, Day06.Open, Day07.Open };
        bool all = true;
        try
        {
            var readings = Diagnostics.RunAsync().GetAwaiter().GetResult();
            if (readings.Length != 3 || Array.Exists(readings, r => string.IsNullOrWhiteSpace(r.Tool)))
                throw new InvalidOperationException("Se esperaban tres diagnósticos reales");
            GD.Print("LAB_SMOKE_DAY_01: OK (diagnósticos ejecutados)");
        }
        catch (Exception ex)
        {
            all = false;
            GD.PushError("LAB_SMOKE_DAY_01: " + ex.GetType().Name + ": " + ex.Message);
        }
        for (int i = 0; i < labs.Length; i++)
        {
            int day = i + 2;
            ILab? lab = null;
            try
            {
                string sandbox = Path.Combine(root, "day" + day.ToString("00"));
                Directory.CreateDirectory(sandbox);
                lab = labs[i](sandbox);
                var help = lab.Execute("help");
                if (string.IsNullOrWhiteSpace(help.Output) || help.Done)
                    throw new InvalidOperationException("help vacío o marca misión terminada");
                var invalid = lab.Execute("comando_inexistente_para_smoke");
                if (invalid.Done)
                    throw new InvalidOperationException("un comando inválido acredita el día");
                GD.Print($"LAB_SMOKE_DAY_{day:00}: OK");
            }
            catch (Exception ex)
            {
                all = false;
                GD.PushError($"LAB_SMOKE_DAY_{day:00}: {ex.GetType().Name}: {ex.Message}");
            }
            finally
            {
                (lab as IDisposable)?.Dispose();
            }
        }
        return all;
    }
}
