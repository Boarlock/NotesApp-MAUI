using CommunityToolkit.Maui.Views;

namespace Notes;

public partial class DeletePopup : Popup<bool> {

	public DeletePopup() {

		InitializeComponent();
	}

    private async void OnYesButtonClicked(object? sender, EventArgs e)
        => await CloseAsync(true);

    private async void OnNoButtonClicked(object? sender, EventArgs e)
        => await CloseAsync(false);
}
