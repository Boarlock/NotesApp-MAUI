using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;

namespace Notes; 

public partial class MainPage : ContentPage {

    private bool _loaded;

    public static bool Navigating { get; set; }

    public IEnumerable<Note> VisibleNotes {

        get {

            string filter = SearchText?.Text ?? string.Empty;

            if (filter.Length == 0)
                return App.Database.Notes;

            return App.Database.Notes
                .Where(n => n.Title.Contains(filter, StringComparison.CurrentCultureIgnoreCase) ||
                            n.Content.Contains(filter, StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }
    }

    public MainPage() {

        InitializeComponent();

        BindingContext = this;
    }
    
    protected override async void OnAppearing() {

        base.OnAppearing();
        Navigating = false;
        OnPropertyChanged(nameof(VisibleNotes));

        if (_loaded)
            return;

        _loaded = true;

        await App.Database.LoadNotesAsync();

#if DEBUG
        App.Database.PopulateTestNotes();
#endif
    }

    private async void OnAddClicked(object? sender, EventArgs e) {

        if (Navigating)
            return;

        Navigating = true;

        await Navigation.PushAsync(new NotePage());
    }

    private void OnSearchClicked(object? sender, EventArgs e) {

        if (Navigating)
            return;

        SearchText.IsVisible = !SearchText.IsVisible;

        if (SearchText.IsVisible)
            SearchText.Focus();

        else
            SearchText.Text = string.Empty;
    }

    private async void OnNoteClicked(object? sender, TappedEventArgs e) {

        if (sender is not BindableObject { BindingContext: Note note } ||
            Navigating)
            return;

        Navigating = true;

        await Navigation.PushAsync(new NotePage(note));
    }

    private async void OnDeleteClicked(object? sender, EventArgs e) {

        if (sender is not BindableObject { BindingContext: Note note } ||
            Navigating)
            return;

        var result = await this.ShowPopupAsync<bool>(new DeletePopup(), new PopupOptions());

        if (result.WasDismissedByTappingOutsideOfPopup || !result.Result)
            return;

        await App.Database.DeleteNoteAsync(note);
        OnPropertyChanged(nameof(VisibleNotes)); // needed while searching
    }

    private void OnSearchChanged(object? sender, TextChangedEventArgs e)
        => OnPropertyChanged(nameof(VisibleNotes));
}
