namespace GameTracker;

public partial class ShareGamePage : ContentPage
{
	ShareGamePageViewModel vm;
    public ShareGamePage(ShareGamePageViewModel vm)
	{
		InitializeComponent();
		this.vm = vm;
		BindingContext = vm;
    }
}