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

    private void OnFieldFocus(object? sender, EventArgs e) {

        if (sender is Entry)
            EntryBorder.Stroke = Color.FromArgb("#427ee4");

        else if (sender is Editor)
            EditorBorder.Stroke = Color.FromArgb("#427ee4");

    }

    private void OnFieldUnfocus(object? sender, EventArgs e) {

        if (sender is Entry)
            EntryBorder.Stroke = Color.FromArgb("#3e434e");

        else if (sender is Editor)
            EditorBorder.Stroke = Color.FromArgb("#3e434e");

    }

    private async Task OnTextChanged(object? sender, EventArgs e)
        => await App.Database.SaveNoteAsync((Note)BindingContext);
}
