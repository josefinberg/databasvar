using Npgsql;
using AnimeTracker.Models;

namespace AnimeTracker.DAL;

public class GenreDal
{
    private string? _connectionString;

    public GenreDal(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("AnimeTrackerDb");
    }

    public List<Genre> GetAll()
    {
        List<Genre> genres = new List<Genre>();
            
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        
        string query = "select genre_id, genre_name from genre";
        using var command = new NpgsqlCommand(query, connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            genres.Add(new Genre
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }
            
        return genres;
    }

    public List<Genre> GetByAnimeId(int animeId)
    {
        List<Genre> animeGenres = new List<Genre>();
        
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        
        string query = "SELECT g.genre_id, g.genre_name " +
                       "FROM anime_genre ag " +
                       "JOIN genre g ON g.genre_id = ag.genre_id " +
                       "WHERE ag.anime_id = @animeId " +
                       "ORDER BY g.genre_name";
        using var command = new NpgsqlCommand(query, connection);
        
        command.Parameters.AddWithValue("animeId", animeId);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            animeGenres.Add(new Genre
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }
        
        return animeGenres;
    }
    
    public Dictionary<string, int> GetAnimeCountPerGenre()
    {
        var result = new Dictionary<string, int>();

        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        string query = "SELECT g.genre_name, COUNT(ag.anime_id) " +
                    "FROM genre g " +
                    "LEFT JOIN anime_genre ag ON ag.genre_id = g.genre_id " +
                    "GROUP BY g.genre_name " +
                    "ORDER BY g.genre_name";

        using var command = new NpgsqlCommand(query, connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(reader.GetString(0), (int)reader.GetInt64(1));
        }

        return result;
    }
}
