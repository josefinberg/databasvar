using System.ComponentModel.DataAnnotations;

namespace AnimeTracker.Models
{
    public class AnimeViewModel
    {
        // Används bara vid redigering
        public int Id { get; set; }

        [Required(ErrorMessage = "Titel måste fyllas i")]
        [StringLength(100, ErrorMessage = "Titeln får vara högst 100 tecken")]
        public string Title { get; set; } = "";

        [Range(1, 10000, ErrorMessage = "Antal avsnitt måste vara minst 1")]
        public int TotalNrEpisodes { get; set; }

        // Id:n för de genrer som kryssats i formuläret
        public List<int> SelectedGenreIds { get; set; } = new List<int>();

        // Alla genrer från databasen, för att visa kryssrutorna
        public List<Genre> AllGenres { get; set; } = new List<Genre>();
    }
}
