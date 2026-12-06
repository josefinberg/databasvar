using AnimeTracker.Models;
using Npgsql;


namespace AnimeTracker.DAL;

public class WatchListDal
{
    private string? _connectionString;

    public WatchListDal(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("AnimeTrackerDb");
    }

    public List<WatchList> GetAll()
    {
        List<WatchList> watchLists = new List<WatchList>();
            
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        
        string query = "SELECT w.watchlist_id, w.episodes_watched, " +
                       "a.anime_id, a.title, a.total_nr_episodes " +
                       "FROM watch_list w " +
                       "JOIN anime_list a ON a.anime_id = w.anime_id " +
                       "ORDER BY a.title";
        
        using var command = new NpgsqlCommand(query, connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            watchLists.Add(new WatchList
            {
                Id = reader.GetInt32(0),
                WatchedEpisodes =  reader.GetInt32(1),
                Anime = new Anime
                {
                    Id = reader.GetInt32(2),
                    Title = reader.GetString(3),
                    TotalNrEpisodes = reader.GetInt32(4) 
                }
            });
        }
            
        return watchLists;
    }
    
    public void Add (int animeId)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        string query = "INSERT INTO watch_list (anime_id) VALUES (@id) ON CONFLICT (anime_id) DO NOTHING";
        using var command = new NpgsqlCommand(query, connection);
        
        command.Parameters.AddWithValue("id", animeId);
        command.ExecuteNonQuery();
    }
    
    public void UpdateWatchedEpisodes(int watchListId, int watchedEpisodes)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        
        string query =
            "UPDATE watch_list " +
            "SET episodes_watched = @watchedEpisodes " +
            "WHERE watchlist_id = @watchListId";
        using var command = new NpgsqlCommand(query, connection);
        
        command.Parameters.AddWithValue("watchedEpisodes", watchedEpisodes);
        command.Parameters.AddWithValue("watchListId", watchListId);
        command.ExecuteNonQuery();
    }

    public void Remove(int watchListId)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        
        string query = "DELETE FROM watch_list WHERE watchlist_id = @watchListId";
        using var command = new NpgsqlCommand(query, connection);
        
        command.Parameters.AddWithValue("watchListId", watchListId);
        command.ExecuteNonQuery();
    }
}