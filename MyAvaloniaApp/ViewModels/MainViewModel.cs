using System;
using System.Collections.ObjectModel;
using MyAvaloniaApp.Services;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyAvaloniaApp.Models;

namespace MyAvaloniaApp.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    partial void OnSearchTextChanged(string value)
    {
        Sessions.Clear();

        var filtered = allSessions
            .Where(x =>
                string.IsNullOrWhiteSpace(value) ||
                x.GameName.Contains(value,
                    StringComparison.OrdinalIgnoreCase));

        foreach (var session in filtered)
            Sessions.Add(session);
    }
    partial void OnSelectedSessionChanged(GameSession? value)
    {
        if (value == null)
            return;

        GameName = value.GameName;
        Location = value.Location;
        Players = value.Players;
        Notes = value.Notes;
        SessionDate = new DateTimeOffset(value.SessionDate);
    }
    [ObservableProperty]
    private string gameName = "";

    [ObservableProperty]
    private string location = "";

    [ObservableProperty]
    private string players = "";

    [ObservableProperty]
    private string notes = "";

    [ObservableProperty]
    private string searchText = "";

    [ObservableProperty]
    private DateTimeOffset? sessionDate = DateTimeOffset.Now;

    [ObservableProperty]
    private GameSession? selectedSession;

    private readonly ObservableCollection<GameSession> allSessions = new();
    public MainViewModel()
    {
        var loaded = SessionStorage.Load();

        foreach (var session in loaded)
        {
            Sessions.Add(session);
            allSessions.Add(session);
        }
    }

    public ObservableCollection<GameSession> Sessions { get; }
        = new();

    [RelayCommand]
    private void AddSession()
    {
        if (string.IsNullOrWhiteSpace(GameName))
            return;

        var session = new GameSession
        {
            GameName = GameName,
            SessionDate = SessionDate?.DateTime ?? DateTime.Today,
            Location = Location,
            Players = Players,
            Notes = Notes
        };

        Sessions.Add(session);
        allSessions.Add(session);

        SessionStorage.Save(allSessions);

        GameName = "";
        Location = "";
        Players = "";
        Notes = "";
        SessionDate = DateTimeOffset.Now;
    }

    [RelayCommand]
    private void DeleteSession()
    {
        if (SelectedSession == null)
            return;

        Sessions.Remove(SelectedSession);
        allSessions.Remove(SelectedSession);

        SessionStorage.Save(allSessions);
    }

   [RelayCommand]
    private void UpdateSession()
    {
        if (SelectedSession == null)
            return;

        int index = allSessions.IndexOf(SelectedSession);

        var updatedSession = new GameSession
        {
            GameName = GameName,
            SessionDate = SessionDate?.DateTime ?? DateTime.Today,
            Location = Location,
            Players = Players,
            Notes = Notes
        };

        allSessions[index] = updatedSession;

        OnSearchTextChanged(SearchText);

        SelectedSession = updatedSession;

        SessionStorage.Save(allSessions);
    }
}