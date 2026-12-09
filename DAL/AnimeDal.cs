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

    public Anime? GetById(int id)
    {
        Anime? anime = null;

        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        string query = "SELECT a.anime_id, a.title, a.total_nr_episodes, g.genre_id, g.genre_name " +
                       "FROM anime_list a " +
                       "LEFT JOIN anime_genre ag ON ag.anime_id = a.anime_id " +
                       "LEFT JOIN genre g ON g.genre_id = ag.genre_id " +
                       "WHERE a.anime_id = @id " +
                       "ORDER BY g.genre_name";

        using var command = new NpgsqlCommand(query, connection);
        command.Parameters.AddWithValue("id", id);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            if (anime == null)
            {
                anime = new Anime
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    TotalNrEpisodes = reader.GetInt32(2)
                };
            }

            if (!reader.IsDBNull(3))
            {
                anime.Genres.Add(new Genre
                {
                    Id = reader.GetInt32(3),
                    Name = reader.GetString(4)
                });
            }
        }

        return anime;
    }

    public void Delete(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        string query = "DELETE FROM anime_list WHERE anime_id = @id";
        using var command = new NpgsqlCommand(query, connection);

        command.Parameters.AddWithValue("id", id);
        command.ExecuteNonQuery();
    }
    
    public int Create(Anime anime)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        
        //Använder transaction eftersom att två separata tabeller updateras.
        using var transaction = connection.BeginTransaction();

        string animeQuery = "INSERT INTO anime_list (title, total_nr_episodes) " +
                            "VALUES (@title, @totalNrEpisodes) " +
                            "RETURNING anime_id";
        using var animeCommand = new NpgsqlCommand(animeQuery, connection, transaction);
        animeCommand.Parameters.AddWithValue("title", anime.Title);
        animeCommand.Parameters.AddWithValue("totalNrEpisodes", anime.TotalNrEpisodes);
        int animeId = (int)animeCommand.ExecuteScalar()!;

        foreach (Genre genre in anime.Genres)
        {
            string genreQuery = "INSERT INTO anime_genre (anime_id, genre_id) VALUES (@animeId, @genreId)";
            using var genreCommand = new NpgsqlCommand(genreQuery, connection, transaction);
            genreCommand.Parameters.AddWithValue("animeId", animeId);
            genreCommand.Parameters.AddWithValue("genreId", genre.Id);
            genreCommand.ExecuteNonQuery();
        }

        transaction.Commit();
        return animeId;
    }

    public void Update(Anime anime)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        string updateQuery = "UPDATE anime_list " +
                            "SET title = @title, total_nr_episodes = @totalNrEpisodes " +
                            "WHERE anime_id = @id";
        using (var updateCommand = new NpgsqlCommand(updateQuery, connection, transaction))
        {
            updateCommand.Parameters.AddWithValue("title", anime.Title);
            updateCommand.Parameters.AddWithValue("totalNrEpisodes", anime.TotalNrEpisodes);
            updateCommand.Parameters.AddWithValue("id", anime.Id);
            updateCommand.ExecuteNonQuery();
        }

        string deleteQuery = "DELETE FROM anime_genre WHERE anime_id = @id";
        using (var deleteCommand = new NpgsqlCommand(deleteQuery, connection, transaction))
        {
            deleteCommand.Parameters.AddWithValue("id", anime.Id);
            deleteCommand.ExecuteNonQuery();
        }

        foreach (Genre genre in anime.Genres)
        {
            string insertQuery = "INSERT INTO anime_genre (anime_id, genre_id) VALUES (@animeId, @genreId)";
            using var insertCommand = new NpgsqlCommand(insertQuery, connection, transaction);
            insertCommand.Parameters.AddWithValue("animeId", anime.Id);
            insertCommand.Parameters.AddWithValue("genreId", genre.Id);
            insertCommand.ExecuteNonQuery();
        }

    transaction.Commit();
}
    
public List<Anime> SearchAnimeByTitle(string searchTerm)
{
    List<Anime> animeSearchList = new List<Anime>();
    Anime? currentAnime = null;

    using var connection = new NpgsqlConnection(_connectionString);
    connection.Open();

    string sql = "SELECT a.anime_id, a.title, a.total_nr_episodes, g.genre_id, g.genre_name " +
                 "FROM anime_list a " +
                 "LEFT JOIN anime_genre ag ON ag.anime_id = a.anime_id " +
                 "LEFT JOIN genre g ON g.genre_id = ag.genre_id " +
                 "WHERE a.title ILIKE @searchTerm " +
                 "ORDER BY a.title, g.genre_name";

    using var command = new NpgsqlCommand(sql, connection);
    command.Parameters.AddWithValue("searchTerm", "%" + searchTerm + "%");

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

            animeSearchList.Add(currentAnime);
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

    return animeSearchList;
}

}
