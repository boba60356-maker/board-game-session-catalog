using System;

namespace MyAvaloniaApp.Models;

public class GameSession
{
    public string GameName { get; set; } = "";

    public DateTime SessionDate { get; set; }

    public string Location { get; set; } = "";

    public string Players { get; set; } = "";

    public string Notes { get; set; } = "";
}