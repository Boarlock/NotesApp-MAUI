using System.Collections.ObjectModel;
using System.Text.Json;

namespace Notes;

public class NotesDB {

    private readonly SemaphoreSlim _saveLock = new(1, 1);

    public static string TempPath { get; } = Path.Combine(FileSystem.AppDataDirectory, "TEMP.json");
    public static string NotesPath { get; } = Path.Combine(FileSystem.AppDataDirectory, "NOTES.json");
    public ObservableCollection<Note> Notes { get; private set; } = [];

    private static readonly JsonSerializerOptions Options = new() {

        WriteIndented = true
    };

    public async Task SaveNotesAsync() {

        await _saveLock.WaitAsync();

        try {

            string json = JsonSerializer.Serialize(Notes, Options);
            await File.WriteAllTextAsync(TempPath, json);
            File.Move(TempPath, NotesPath, true);
        }
        finally {

            _saveLock.Release();
        }
    }

    public async Task LoadNotesAsync() {

        if (!File.Exists(NotesPath)) {

            Notes = [];
            return;
        }

        string json = await File.ReadAllTextAsync(NotesPath);

        Notes = JsonSerializer.Deserialize<ObservableCollection<Note>>(json, Options) ?? [];
    }
}
