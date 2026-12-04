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
        
    }
}
