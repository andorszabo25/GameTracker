using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameTracker
{
    internal class SQLiteGameDataBase : IGameDataBase
    {
        SQLiteOpenFlags flags = SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create;

        string dbPath = Path.Combine(FileSystem.Current.AppDataDirectory, "games.db3");

        SQLiteAsyncConnection db;
        public SQLiteGameDataBase()
        {
            db = new SQLiteAsyncConnection(dbPath, flags);
            db.CreateTableAsync<Game>().Wait();
        }

        public async Task CreateGameAsync(Game game)
        {
            await db.InsertAsync(game);
        }

        public async Task DeleteGameAsync(Game game)
        {
            await db.DeleteAsync(game);
        }

        public async Task<List<Game>> GetAllGamesAsync()
        {
            return await db.Table<Game>().ToListAsync();
        }

        public async Task<Game> GetGameAsync(int id)
        {
            return await db.Table<Game>().Where(g => g.Id == id).FirstOrDefaultAsync();
        }

        public async Task UpdateGameAsync(Game game)
        {
            await db.UpdateAsync(game);
        }
    }
}
