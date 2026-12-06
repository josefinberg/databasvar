using Npgsql;
using AnimeTracker.Models;

namespace AnimeTracker.DAL;

public class AnimeDal
{
    private readonly string? _connectionString;

    public AnimeDal(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("AnimeTrackerDb");
    }

    public List<Anime> GetAllAnime()
    {
        List<Anime> animeList = new List<Anime>();
        Anime? currentAnime = null;

        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        string query = "SELECT a.anime_id, a.title, a.total_nr_episodes, g.genre_id, g.genre_name " +
                       "FROM anime_list a " +
                       "LEFT JOIN anime_genre ag ON ag.anime_id = a.anime_id " +
                       "LEFT JOIN genre g ON g.genre_id = ag.genre_id " +
                       "ORDER BY a.title, g.genre_name";

        using var command = new NpgsqlCommand(query, connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            int animeId = reader.GetInt32(0);

            if (currentAnime == null || currentAnime.Id != animeId)
            {
                currentAnime = new Anime
                {
                    Id = animeId,
                    Title = reader.GetString(1),
                    TotalNrEpisodes = reader.GetInt32(2)
                };
                animeList.Add(currentAnime);
            }

            if (!reader.IsDBNull(3))
            {
                currentAnime.Genres.Add(new Genre
                {
                    Id = reader.GetInt32(3),
                    Name = reader.GetString(4)
                });
            }
        }

        return animeList;
    }

    public List<Anime> GetUnwatchedAnime()
    {
        List<Anime> animeList = new List<Anime>();
        Anime? currentAnime = null;

        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        string query = "SELECT a.anime_id, a.title, a.total_nr_episodes, g.genre_id, g.genre_name " +
                       "FROM anime_list a " +
                       "LEFT JOIN anime_genre ag ON ag.anime_id = a.anime_id " +
                       "LEFT JOIN genre g ON g.genre_id = ag.genre_id " +
                       "WHERE a.anime_id NOT IN (SELECT anime_id FROM watch_list) " +
                       "ORDER BY a.title, g.genre_name";

        using var command = new NpgsqlCommand(query, connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            int animeId = reader.GetInt32(0);

            if (currentAnime == null || currentAnime.Id != animeId)
            {
                currentAnime = new Anime
                {
                    Id = animeId,
                    Title = reader.GetString(1),
                    TotalNrEpisodes = reader.GetInt32(2)
                };
                animeList.Add(currentAnime);
            }

            if (!reader.IsDBNull(3))
            {
                currentAnime.Genres.Add(new Genre
                {
                    Id = reader.GetInt32(3),
                    Name = reader.GetString(4)
                });
            }
        }

        return animeList;
    }
}
