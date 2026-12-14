using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Notes;

public class Note : INotifyPropertyChanged {

    public event PropertyChangedEventHandler? PropertyChanged;
    public void Notify([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new(name));

    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime Created { get; init; } = DateTime.UtcNow;

    public string CreatedStringClean => Created.ToLocalTime().ToString("MMM dd, yyyy '●' hh:mm tt");
    public bool NotFiltered => Title.Contains(MainPage.Filter) || Content.Contains(MainPage.Filter);

    [JsonIgnore]
    public bool Saved {

        get;
        set {

            field = value;
            Notify();
        }
    } = true;

    public string Title {

        get;
        set {

            field = value;
            Notify();
        }
    } = string.Empty;

    public string Content {

        get;
        set {

            field = value;
            Notify();
        }
    } = string.Empty;

    public DateTime LastModified {

        get;
        set {

            field = value;
            Notify();
            Notify(nameof(LastModifiedStringClean));
        }
    } = DateTime.UtcNow;

    public string LastModifiedStringClean => LastModified.ToLocalTime().ToString("MMM dd, yyyy '●' hh:mm tt");
}
