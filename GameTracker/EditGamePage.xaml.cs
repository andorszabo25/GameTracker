using CommunityToolkit.Mvvm.Messaging;

namespace GameTracker;

public partial class EditGamePage : ContentPage
{
	EditGamePageViewModel vm;
    public EditGamePage(EditGamePageViewModel viewModel)
	{
		InitializeComponent();
		this.vm = viewModel;
		BindingContext = vm;

        WeakReferenceMessenger.Default.Register<string>(this, async (recipient, message) =>
        {
            await DisplayAlert("Error", message, "Close");
        });
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        vm.InitCopy();
    }
}