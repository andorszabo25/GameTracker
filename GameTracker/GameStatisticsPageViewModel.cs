using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameTracker
{
    public partial class GameStatisticsPageViewModel : ObservableObject
    {
        string favouritePlatform;

        IGameDataBase db;

        [ObservableProperty]
        Game mostPlayedGame1;

        [ObservableProperty]
        Game mostPlayedGame2;

        [ObservableProperty]
        Game mostPlayedGame3;

        [ObservableProperty]
        string favouriteGenre;

        [ObservableProperty]
        string favouritePlatformURL;

        [ObservableProperty]
        bool isGameVisible1;

        [ObservableProperty]
        bool isGameVisible2;

        [ObservableProperty]
        bool isGameVisible3;

        public ObservableCollection<Game> CompletedGames { get; set; }
        public GameStatisticsPageViewModel(IGameDataBase db)
        {
            CompletedGames = new ObservableCollection<Game>();
            this.db = db;
        }

        public async Task InitAsync()
        {
            var games = await db.GetAllGamesAsync();

            var filteredGames = games.OrderByDescending(g => g.PlayTime).Take(3).ToList();

            MostPlayedGame1 = null;
            MostPlayedGame2 = null;
            MostPlayedGame3 = null;

            if (filteredGames.Count > 0) MostPlayedGame1 = filteredGames[0];
            if (filteredGames.Count > 1) MostPlayedGame2 = filteredGames[1];
            if (filteredGames.Count > 2) MostPlayedGame3 = filteredGames[2];

            IsGameVisible1 = MostPlayedGame1 != null;
            IsGameVisible2 = MostPlayedGame2 != null;
            IsGameVisible3 = MostPlayedGame3 != null;

            CompletedGames.Clear();

            var filteredGames2 = games.Where(g => g.Progress >= 1).ToList();
            filteredGames2.ForEach(g => CompletedGames.Add(g));

            FavouriteGenre = games.GroupBy(g => g.Genre).OrderByDescending(g => g.Count()).FirstOrDefault().Key ?? "";

            FavouritePlatformURL = games.GroupBy(g => g.PlatformURL).OrderByDescending(g => g.Count()).FirstOrDefault().Key ?? "";

            favouritePlatform = FavouritePlatformURL == "pc.png" ? "PC"
                : FavouritePlatformURL == "xbox.png" ? "XBOX"
                : FavouritePlatformURL == "playstation.png" ? "PS"
                : FavouritePlatformURL == "nintendo.png" ? "NINTENDO"
                : FavouritePlatformURL == "mobile.png" ? "MOBILE"
                : "";
        }

        [RelayCommand]
        async Task ShareStatsAsync()
        {
            string achievementStats = "";
            foreach (var game in CompletedGames)
            {
                achievementStats += $"{game.Title} ({game.AchievementStat})\n";
            }
            if (Connectivity.Current.NetworkAccess != NetworkAccess.None)
            {
                await Share.Default.RequestAsync(new ShareTextRequest()
                {
                    Title = "My Game Collection Statistics",
                    Text = $"Most played: {MostPlayedGame1.Title} - {MostPlayedGame1.PlayTime} hrs \n\nCompleted game(s):\n {achievementStats} \n\nFavourite genre: {FavouriteGenre} \n\nFavourite platform: {favouritePlatform}"
                });
            }
            else
                WeakReferenceMessenger.Default.Send("Network connection unavailable.");
        }
    }
}
