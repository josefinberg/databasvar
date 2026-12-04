using Npgsql;
using AnimeTracker.Models;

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

        public List<Anime> GetAllAnime() => GetAnime(onlyUnwatched: false);

        public List<Anime> GetUnwatchedAnime() => GetAnime(onlyUnwatched: true);

        private List<Anime> GetAnime(bool onlyUnwatched)
        {
            var animeList = new List<Anime>();

            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            string sql = $@"
                SELECT 
                    a.anime_id,
                    a.title,
                    a.total_nr_episodes,
                    COALESCE(string_agg(g.genre_name, ', ' ORDER BY g.genre_name), '') AS genre
                FROM anime_list a
                LEFT JOIN anime_genre ag ON a.anime_id = ag.anime_id
                LEFT JOIN genre g ON ag.genre_id = g.genre_id
                {(onlyUnwatched ? "WHERE NOT EXISTS (SELECT 1 FROM watch_list w WHERE w.anime_id = a.anime_id)" : "")}
                GROUP BY a.anime_id, a.title, a.total_nr_episodes
                ORDER BY a.title;";

            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                animeList.Add(new Anime
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    TotalNrEpisodes = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                    Genre = reader.GetString(3)
                });
            }

            return animeList;
        }

        public void MarkAsWatched(int animeId)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            using var command = new NpgsqlCommand(
                "INSERT INTO watch_list (anime_id) VALUES (@id) ON CONFLICT (anime_id) DO NOTHING",
                connection);
            command.Parameters.AddWithValue("id", animeId);
            command.ExecuteNonQuery();
        }
    }
}