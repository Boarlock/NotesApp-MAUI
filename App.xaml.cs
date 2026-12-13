
namespace Notes;

public partial class App : Application {

    public static NotesDB Database { get; } = new();

    public App()
        => InitializeComponent();
    
    protected override Window CreateWindow(IActivationState? activationState)
        => new(new AppShell());
}
