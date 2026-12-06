namespace GameTracker
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(EditGamePage), typeof(EditGamePage));
            Routing.RegisterRoute(nameof(GameStatisticsPage), typeof(GameStatisticsPage));
            Routing.RegisterRoute(nameof(ShareGamePage), typeof(ShareGamePage));
            Routing.RegisterRoute(nameof(AboutPage), typeof(AboutPage));
            Routing.RegisterRoute(nameof(GameCollectionPage), typeof(GameCollectionPage));
        }
    }
}
