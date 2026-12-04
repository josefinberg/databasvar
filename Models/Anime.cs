namespace AnimeTracker.Models
{
    public class Anime
    {
       public int Id {get;set;}
       public string Title {get;set;} ="";
       public int TotalNrEpisodes {get;set;}
       public List<Genre> Genres {get;set;} = new List<Genre>();
    }
}
