using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameTracker
{
    public partial class MainPageViewModel : ObservableObject
    {
        [RelayCommand]
        async Task GoToGameCollectionPageAsync()
        {
            await Shell.Current.GoToAsync(nameof(GameCollectionPage));
        }

        [RelayCommand]
        async Task GoToGameStatisticsPageAsync()
        {
            await Shell.Current.GoToAsync(nameof(GameStatisticsPage));
        }
        [RelayCommand]
        async Task GoToAboutPageAsync()
        {
            await Shell.Current.GoToAsync(nameof(AboutPage));
        }
    }
}
