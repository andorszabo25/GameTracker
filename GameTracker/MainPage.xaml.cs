namespace GameTracker
{
    public partial class MainPage : ContentPage
    {

        MainPageViewModel vm;
        public MainPage(MainPageViewModel vm)
        {
            InitializeComponent();
            this.vm = vm;
            BindingContext = vm;
        }
        

    }
}
