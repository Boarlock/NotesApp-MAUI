
using System.Collections.ObjectModel;

namespace Notes; 

public partial class MainPage : ContentPage {

    public static bool Navigating { get; set; }

    public ObservableCollection<Note> Notes => App.Database.Notes;

    public MainPage() {

        InitializeComponent();

        BindingContext = this;
    }
    
    protected override async void OnAppearing() {

        base.OnAppearing();

        await App.Database.LoadNotesAsync();

#if DEBUG
        App.Database.PopulateTestNotes();
#endif
    }

    private async void OnAddClicked(object? sender, TappedEventArgs e) {

        if (Navigating)
            return;

        Navigating = true;

        await Navigation.PushAsync(new NotePage());
    }

    private async void OnSearchClicked(object? sender, TappedEventArgs e) {

        if (Navigating)
            return;
    }

    private async void OnNoteClicked(object? sender, TappedEventArgs e) {

        if (sender is not BindableObject { BindingContext: Note note } ||
            Navigating)
            return;

        Navigating = true;

        await Navigation.PushAsync(new NotePage(note));
    }

    private async void OnDotsClicked(object? sender, EventArgs e) {

        if (sender is not BindableObject { BindingContext: Note note } ||
            Navigating)
            return;
    }
}
