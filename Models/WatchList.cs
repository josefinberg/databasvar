namespace AnimeTracker.Models;

public class WatchList
{
    public int Id { get; set; }
    public int WatchedEpisodes { get; set; }
    public required Anime Anime { get; set; }
    
}