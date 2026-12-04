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

    public List<Genre> GetAllGenres()
    {
        List<Genre> genres = new List<Genre>();
            
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        
        string query = "select genre_id, genre_name from genres";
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
}