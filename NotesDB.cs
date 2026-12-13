using System.Text.Json;

namespace Notes;

public class NotesDB {

    public static string NotesPath { get; } = Path.Combine(FileSystem.AppDataDirectory, "NOTES.json");
    public List<Note> Notes = null!;

    private static readonly JsonSerializerOptions Options = new() {

        WriteIndented = true
    };

    public static async Task SaveNotesAsync(List<Note> notes) {

        string json = JsonSerializer.Serialize(notes, Options);

        await File.WriteAllTextAsync(NotesPath, json);
    }

    public async Task LoadNotesAsync() {

        if (!File.Exists(NotesPath)) {

            Notes = [];
            return;
        }

        string json = await File.ReadAllTextAsync(NotesPath);

        Notes = JsonSerializer.Deserialize<List<Note>>(json, Options) ?? [];
    }
}
