using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameTracker
{
    [QueryProperty(nameof(ToEdit), "GameToEdit")]
    public partial class EditGamePageViewModel : ObservableObject
    {
        [ObservableProperty]
        Game toEdit;

        [ObservableProperty]
        Game editedGame;

        public void InitCopy()
        {
            EditedGame = ToEdit.GetCopy();
        }

        [RelayCommand]
        async Task SaveGameAsync()
        {
            var param = new ShellNavigationQueryParameters() 
            {
                {"EditedGame", EditedGame }
            };
            await Shell.Current.GoToAsync("..", param);
        }

        [RelayCommand]
        async Task CancelEditAsync()
        {
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        async Task OpenImageAsync()
        {
            var image = await MediaPicker.Default.PickPhotoAsync();

            if (image != null)
            {
                string URL = Path.Combine(FileSystem.Current.AppDataDirectory, image.FileName);
                if (!File.Exists(URL))
                {
                    using Stream stream = await image.OpenReadAsync();
                    using FileStream fs = File.OpenWrite(URL);
                    await stream.CopyToAsync(fs);
                }
                EditedGame.ImageURL = URL;
            }
        }

        [RelayCommand]
        async Task TakePhotoAsync()
        {
            if (!MediaPicker.IsCaptureSupported)
                WeakReferenceMessenger.Default.Send("Photo and video capture is not supported on this device.");

            var image = await MediaPicker.Default.CapturePhotoAsync();

            if (image != null)
            {
                string URL = Path.Combine(FileSystem.CacheDirectory, image.FileName);
                if (!File.Exists(URL))
                {
                    using Stream stream = await image.OpenReadAsync();
                    using FileStream fs = File.OpenWrite(URL);
                    await stream.CopyToAsync(fs);
                }
                EditedGame.ImageURL = URL;
            }
        }
    }
}
