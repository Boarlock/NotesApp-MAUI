
namespace Notes;

public partial class App : Application {

    public static NotesDB Database { get; } = new();

    public App() {

        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState) {

        GetDatabase().Wait();

        return new Window(new AppShell());
    }

    private static async Task GetDatabase()
        => await Database.LoadNotesAsync();
}
