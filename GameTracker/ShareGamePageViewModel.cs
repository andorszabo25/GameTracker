using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace GameTracker
{
    [QueryProperty(nameof(GameToShare), "GameToShare")]
    public partial class ShareGamePageViewModel : ObservableObject
    {

        [ObservableProperty]
        Game gameToShare;

        public string ShareText { get; set; }


        [RelayCommand]
        async Task ShareDetailsTextAsync()
        {
            await Share.Default.RequestAsync(new ShareTextRequest()
            {
                Title = "Favourite game",
                Text = $"{GameToShare.Title} | {GameToShare.Genre} | {GameToShare.Description} | {GameToShare.Platform} | {GameToShare.PlayTime} hours \n{ShareText}"
            });
        }

        [RelayCommand]
        async Task ShareDetailsFileAsync()
        {
            string detailsFilePath = Path.Combine(FileSystem.Current.AppDataDirectory, "gameDetails.json");
            File.WriteAllText(detailsFilePath, ShareText);
            await Share.Default.RequestAsync(new ShareMultipleFilesRequest()
            {
                Title = "Favourite game",
                Files = new List<ShareFile>
                {
                    new ShareFile(GameToShare.ImageURL),
                    new ShareFile(detailsFilePath)
                }
            });
        }

        [RelayCommand]
        async Task CancelAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
