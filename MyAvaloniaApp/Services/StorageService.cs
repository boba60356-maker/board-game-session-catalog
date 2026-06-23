using System.Collections.ObjectModel;
using System.Text.Json;
using MyAvaloniaApp.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MyAvaloniaApp.Services;

public static class SessionStorage
{
    private const string FileName = "sessions.json";

    public static void Save(IEnumerable<GameSession> sessions)
    {
        var json = JsonSerializer.Serialize(
            sessions,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(FileName, json);
    }

    public static List<GameSession> Load()
    {
        if (!File.Exists(FileName))
            return new List<GameSession>();

        var json = File.ReadAllText(FileName);

        return JsonSerializer.Deserialize<List<GameSession>>(json)
               ?? new List<GameSession>();
    }
}