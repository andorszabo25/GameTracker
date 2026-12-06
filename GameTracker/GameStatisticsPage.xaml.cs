using System.Threading.Tasks;

namespace GameTracker;

public partial class GameStatisticsPage : ContentPage
{
	GameStatisticsPageViewModel vm;
	public GameStatisticsPage(GameStatisticsPageViewModel vm)
	{
		InitializeComponent();
		this.vm = vm;
		BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
		await vm.InitAsync();
    }
}