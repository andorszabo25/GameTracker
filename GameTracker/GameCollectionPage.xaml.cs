using System.Threading.Tasks;

namespace GameTracker;

public partial class GameCollectionPage : ContentPage
{
	GameCollectionPageViewModel vm;
    public GameCollectionPage(GameCollectionPageViewModel viewModel)
	{
		InitializeComponent();
		this.vm = viewModel;
		BindingContext = vm;
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await vm.InitAsync();
    }
}