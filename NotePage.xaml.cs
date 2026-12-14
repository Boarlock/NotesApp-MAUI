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

    private async void OnTextChanged(object? sender, TextChangedEventArgs e) {

        // ignore the initial fill from binding
        if (sender is not VisualElement { IsFocused: true })
            return;

        Note note = (Note)BindingContext;
        note.LastModified = DateTime.UtcNow;

        try {

            await App.Database.SaveNoteAsync(note);
        }
        catch (Exception ex) {

            await DisplayAlertAsync("Save failed", ex.Message, "OK");
        }
    }
}
