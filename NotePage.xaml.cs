namespace Notes;

public partial class NotePage : ContentPage {

    public NotePage() {

        InitializeComponent();
        BindingContext = new Note();
    }

    public NotePage(Note note) {

		InitializeComponent();

        BindingContext = note;
    }

    protected override async void OnAppearing() {

        MainPage.Navigating = false;
    }
}
