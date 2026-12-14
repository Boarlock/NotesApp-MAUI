using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using Microsoft.Maui.Controls.Shapes;

namespace Notes;

public partial class NotePage : ContentPage {

    private int _saveVersion;

    public static bool Navigating => MainPage.Navigating;

    public NotePage() {

        InitializeComponent();
        BindingContext = new Note();
    }

    public NotePage(Note note) {

		InitializeComponent();

        BindingContext = note;
    }

    protected override void OnAppearing() {

        base.OnAppearing();

        MainPage.Navigating = false;
    }

    private async void OnDeleteClicked(object? sender, EventArgs e) {

        if (Navigating)
            return;

        var result = await this.ShowPopupAsync<bool>(new DeletePopup(), new PopupOptions {

            Shape = new RoundRectangle {

                CornerRadius = new CornerRadius(20),
                StrokeThickness = 2,
                Stroke = Colors.LightGray
            }
        });

        if (!result.WasDismissedByTappingOutsideOfPopup && result.Result) {

            MainPage.Navigating = true;

            await App.Database.DeleteNoteAsync((Note)BindingContext);
            await Shell.Current.GoToAsync("..");
        }
    }

    private void OnFieldFocus(object? sender, EventArgs e) {

        if (Navigating)
            return;

        if (sender is Entry)
            EntryBorder.Stroke = Color.FromArgb("#427ee4");

        else if (sender is Editor)
            EditorBorder.Stroke = Color.FromArgb("#427ee4");
    }

    private void OnFieldUnfocus(object? sender, EventArgs e) {

        if (Navigating)
            return;

        if (sender is Entry)
            EntryBorder.Stroke = Color.FromArgb("#3e434e");

        else if (sender is Editor)
            EditorBorder.Stroke = Color.FromArgb("#3e434e");

    }

    private async void OnTextChanged(object? sender, TextChangedEventArgs e) {

        // ignore the initial fill from binding
        if (sender is not VisualElement { IsFocused: true } ||
            Navigating)
            return;

        Note note = (Note)BindingContext;
        note.LastModified = DateTime.UtcNow;
        note.Saved = false;

        int version = ++_saveVersion;

        try {

            await App.Database.SaveNoteAsync(note);
        }
        catch (Exception ex) {

            await DisplayAlertAsync("Save failed", ex.Message, "OK");
            return;
        }

        await Task.Delay(500);

        if (version == _saveVersion)
            note.Saved = true;
    }
}
