using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GameTracker
{
    [QueryProperty(nameof(EditedGame), "EditedGame")]
    public partial class GameCollectionPageViewModel : ObservableObject
    {
        List<Game> allGames;

        Game selectedGame;

        [ObservableProperty]
        string searchText;

        [ObservableProperty]
        Game editedGame;


        IGameDataBase db;
        public ObservableCollection<Game> Games { get; set; }

        public bool IsSelected => SelectedGame != null;

        public GameCollectionPageViewModel(IGameDataBase db)
        {
            this.db = db;
            Games = new ObservableCollection<Game>();
        }

        public Game SelectedGame
        {
            get { return selectedGame; }
            set
            {
                selectedGame = value;
                OnPropertyChanged();

                EditGameCommand.NotifyCanExecuteChanged();
                ShareGameCommand.NotifyCanExecuteChanged();
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            var result = allGames.Where(g => g.Title.StartsWith(value ?? "", StringComparison.OrdinalIgnoreCase));

            Games.Clear();
            foreach (var game in result)
            {
                Games.Add(game);
            }
        }

        async partial void OnEditedGameChanged(Game value)
        {
            if (value != null)
            {
                EditedGame.Title = EditedGame.Title.ToUpper();
                EditedGame.Genre = EditedGame.Genre.ToUpper();

                int appId = await GetAppIdAsync(EditedGame.Title);
                if (appId != 0)
                {
                    EditedGame.AchievementsCount = await GetAchievementCountAsync(appId);

                    if (EditedGame.CompletedAchievements > EditedGame.AchievementsCount)
                        EditedGame.CompletedAchievements = EditedGame.AchievementsCount;

                    EditedGame.Progress = (double)EditedGame.CompletedAchievements /EditedGame.AchievementsCount;

                    EditedGame.AchievementStat = $"{EditedGame.CompletedAchievements} / {EditedGame.AchievementsCount}";
                }
                EditedGame.IsCompleted = EditedGame.Progress >= 1;

                if (value.Id != 0)
                {
                    await db.UpdateGameAsync(value);
                   
                    var gameToUpdate = Games.FirstOrDefault(g => g.Id == value.Id);
                    if (gameToUpdate != null)
                    {
                        int index = Games.IndexOf(gameToUpdate);
                        Games[index] = value;
                    }
                }
                else
                {
                    await db.CreateGameAsync(value);
                    Games.Add(value);
                }

                SelectedGame = null;
                EditedGame = null;
            }
        }

        async Task<int> GetAppIdAsync(string gameName)
        {
            string url = $"https://store.steampowered.com/api/storesearch/" +
                         $"?term={Uri.EscapeDataString(gameName)}&l=english&cc=HU";

            using HttpClient client = new HttpClient();

            string response = await client.GetStringAsync(url);

            using JsonDocument document = JsonDocument.Parse(response);

            var items = document.RootElement.GetProperty("items");

            if (items.GetArrayLength() == 0)
                return 0;

            return items[0].GetProperty("id").GetInt32();
        }
        async Task<int> GetAchievementCountAsync(int appId)
        {
            string apiKey = "A2DF370B3CC42FCE32B6FFF890A0DB69";

            string url = $"https://api.steampowered.com/ISteamUserStats/GetSchemaForGame/v2/" +
                         $"?key={apiKey}&appid={appId}&l=english";

            using HttpClient client = new HttpClient();

            string response = await client.GetStringAsync(url);

            using JsonDocument document = JsonDocument.Parse(response);

            var achievements = document.RootElement
                .GetProperty("game")
                .GetProperty("availableGameStats")
                .GetProperty("achievements");

            return achievements.GetArrayLength();
        }
        public async Task InitAsync()
        {
            var gamesList = await db.GetAllGamesAsync();

            Games.Clear();
            gamesList.ForEach(g => Games.Add(g));

            allGames = gamesList;
        }

        [RelayCommand]
        async Task AddGameAsync()
        {
            var param = new ShellNavigationQueryParameters()
            {
                {"GameToEdit", new Game() }
            };
            await Shell.Current.GoToAsync(nameof(EditGamePage), param);
        }

        
        [RelayCommand(CanExecute = nameof(IsSelected))]
        async Task EditGameAsync()
        {
            var param = new ShellNavigationQueryParameters()
            {
                {"GameToEdit", SelectedGame }
            };
            await Shell.Current.GoToAsync(nameof(EditGamePage), param);
        }


        [RelayCommand(CanExecute = nameof(IsSelected))]
        async Task ShareGameAsync()
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.None)
            {
                var param = new ShellNavigationQueryParameters()
                {
                    {"GameToShare", SelectedGame }
                };
                await Shell.Current.GoToAsync(nameof(ShareGamePage), param);
            }
            else
                WeakReferenceMessenger.Default.Send("Network connection unavailable.");
        }

        [RelayCommand]
        async Task DeleteGame(Game game)
        {
            await db.DeleteGameAsync(game);
            Games.Remove(game);
        }
    }
}
