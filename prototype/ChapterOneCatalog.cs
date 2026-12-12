#nullable enable
using Godot;
using System;
using System.Collections.Generic;
using System.Text.Json;

/// <summary>Datos narrativos de los siete días; no decide el aprobado de laboratorios.</summary>
public static class ChapterOneCatalog
{
    public sealed record Day(string Id, string RoadmapTitle, string Mission, string Room,
        string Artifact, string TestFamily, string NextClue, string Background);

    private static readonly Dictionary<int, Day> Cache = new();
    private const string Path = "res://data/chapter01.json";

    public static Day Get(int day)
    {
        if (day < 1 || day > 7) throw new ArgumentOutOfRangeException(nameof(day));
        if (Cache.Count == 0) Load();
        return Cache[day];
    }

    private static void Load()
    {
        string json = Godot.FileAccess.GetFileAsString(Path);
        if (string.IsNullOrWhiteSpace(json))
            throw new InvalidOperationException("Falta el catálogo del capítulo 1: " + Path);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.GetProperty("schema").GetString() != "fde-game-chapter/0.2")
            throw new InvalidOperationException("Versión de catálogo no soportada");
        var items = root.GetProperty("days");
        if (items.GetArrayLength() != 7)
            throw new InvalidOperationException("El capítulo 1 debe contener siete días");
        foreach (var item in items.EnumerateArray())
        {
            string id = Required(item, "id");
            if (!int.TryParse(id, out int number) || number < 1 || number > 7 || Cache.ContainsKey(number))
                throw new InvalidOperationException("ID de misión repetido o inválido: " + id);
            Cache.Add(number, new Day(id, Required(item, "roadmap_title"),
                Required(item, "mission"), Required(item, "room"), Required(item, "artifact"),
                Required(item, "test_family"), Required(item, "next_clue"), Required(item, "background")));
        }
        for (int i = 1; i <= 7; i++)
            if (!Cache.ContainsKey(i)) throw new InvalidOperationException("Falta el día " + i);
    }

    private static string Required(JsonElement item, string key)
    {
        string? value = item.GetProperty(key).GetString();
        if (string.IsNullOrWhiteSpace(value)) throw new InvalidOperationException("Campo vacío: " + key);
        return value;
    }
}
