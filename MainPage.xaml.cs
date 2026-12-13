namespace Notes; 

public partial class MainPage : ContentPage {

    public List<Note> Notes = [];

    public MainPage() {

        InitializeComponent();
    }

    protected override async void OnAppearing() {

        base.OnAppearing();

        if (App.Database.Notes.Count > 0)
            Notes = App.Database.Notes;
    }
}
