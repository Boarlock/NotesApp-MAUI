
using System.Collections.ObjectModel;

namespace Notes; 

public partial class MainPage : ContentPage {

    public ObservableCollection<Note> Notes => App.Database.Notes;

    public MainPage() {

        InitializeComponent();

        BindingContext = this;
    }
    
    protected override async void OnAppearing() {

        base.OnAppearing();

        await App.Database.LoadNotesAsync();
    }
}
