using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace GameTracker
{
    public partial class Game : ObservableObject
    {
        [ObservableProperty]
        [property:PrimaryKey, AutoIncrement]
        int id;
        
        [ObservableProperty]
        string title;
        
        [ObservableProperty]
        string genre;

        [ObservableProperty]
        string description;

        [ObservableProperty]
        string platform;

        [ObservableProperty]
        string platformURL;

        [ObservableProperty]
        double playTime;

        [ObservableProperty]
        int completedAchievements;

        [ObservableProperty]
        int achievementsCount;

        [ObservableProperty]
        string achievementStat;

        [ObservableProperty]
        bool isCompleted;

        [ObservableProperty]
        double progress;

        [ObservableProperty]
        string imageURL;


        public Game GetCopy()
        {
            return (Game)this.MemberwiseClone();
        }

        partial void OnPlatformChanged(string value)
        {
            string gamePlatform = value.ToLower();

            PlatformURL = gamePlatform == "pc" ? "pc.png"
                : gamePlatform == "switch" || gamePlatform == "nintendo" ? "nintendo.png"
                : gamePlatform == "ps" || gamePlatform == "playstation" ? "playstation.png"
                : gamePlatform == "xbox" ? "xbox.png"
                : gamePlatform == "mobile" || gamePlatform == "phone" ? "mobile.png"
                : string.Empty;
        }
    }
}
