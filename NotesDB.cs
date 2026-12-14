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

    public async Task SaveNoteAsync(Note note) {

        await _saveLock.WaitAsync();

        ObservableCollection<Note> newNotes = [..Notes];

        int ind = Notes.IndexOf(Notes.First(n => n.Id == note.Id));

        if (ind == -1)
            newNotes.Add(note);

        else
            newNotes[ind] = note;

        try {

            string json = JsonSerializer.Serialize(newNotes, Options);
            await File.WriteAllTextAsync(TempPath, json);
            File.Move(TempPath, NotesPath, true);
            Notes = newNotes;
        }
        finally {

            _saveLock.Release();
        }
    }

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

        List<Note> loaded = [];

        if (File.Exists(NotesPath)) {

            string json = await File.ReadAllTextAsync(NotesPath);
            loaded = JsonSerializer.Deserialize<List<Note>>(json, Options) ?? [];
        }

        Notes.Clear();

        foreach (Note note in loaded)
            Notes.Add(note);
    }

#if DEBUG
    public void PopulateTestNotes(int count = 30) {

        if (Notes.Count > 0)
            return;

        for (int i = 1; i <= count; i++) {

            DateTime time = DateTime.UtcNow.AddHours(-7 * i);

            Notes.Add(new Note {

                Title = i % 5 == 0
                    ? $"Note {i} with a very long title that should get cut off at the end"
                    : $"Note {i}",
                Content = $"Test content for note {i}.",
                Created = time,
                LastModified = time
            });
        }
    }
#endif
}
