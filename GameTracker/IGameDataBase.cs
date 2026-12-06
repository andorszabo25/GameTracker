using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameTracker
{
    public interface IGameDataBase
    {
        Task<List<Game>> GetAllGamesAsync();
        Task<Game> GetGameAsync(int id);
        Task CreateGameAsync(Game game);
        Task UpdateGameAsync(Game game);
        Task DeleteGameAsync(Game game);
    }
}
