using Npgsql;

namespace AnimeTracker.DAL
{
    public class AnimeTitleDal
    {
        private string? _connectionString;

        public AnimeTitleDal(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AnimeTrackerDb");
        }

        public List<string> GetAllAnimeTitles()
        {
            List<string> animeNames = new List<string>();
            
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();
            
            using var command = new NpgsqlCommand("SELECT total_nr_episodes, title FROM anime_list", connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                animeNames.Add(reader.GetString(1));
            }
            
            return animeNames;
        }
        public List<string> GetAllAnime()
        {
            List<Anime> animeList = new List<Anime>();
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();
            string sql = "SELECT anime_id, title, total_nr_episodes, genre, is_favorite, has_watched FROM anime_list";
            using var command = new NpgsqlCommand(sql, connection); 
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                Anime anime = new Anime
                {
                    AnimeId = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    TotalNrEpisodes = reader.GetInt32(2),
                    Genre = reader.GetString(3),
                    IsFavorite = reader.GetBoolean(4),
                    HasWatched = reader.GetBoolean(5)
                };
                animeList.Add(anime);
            }
            return animeList;   
        }
        
    }
}
