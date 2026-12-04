using AnimeTracker.DAL;
using Microsoft.AspNetCore.Mvc;
using AnimeTracker.Models;


namespace AnimeTracker.Controllers
{
    public class AnimeController : Controller
    {
        private readonly AnimeTitleDal _animeTitleDal;
        public AnimeController(AnimeTitleDal animeTitleDal)
        {
            _animeTitleDal = animeTitleDal;
        }
        
        private static List<Anime> animeList = new List<Anime>
        {
            new Anime { Id = 1,  Title = "Jujutsu Kaisen", TotalNrEpisodes = 47, HasWatched = true },
            new Anime { Id = 2,  Title = "Naruto", TotalNrEpisodes = 220 },
            new Anime { Id = 3,  Title = "One Piece", TotalNrEpisodes = 1000, HasWatched = true },
            new Anime { Id = 4,  Title = "Attack on Titan", TotalNrEpisodes = 75 },
            new Anime { Id = 5,  Title = "Demon Slayer", TotalNrEpisodes = 44 },
            new Anime { Id = 6,  Title = "My Hero Academia", TotalNrEpisodes = 88, HasWatched = true },
            new Anime { Id = 7,  Title = "Death Note", TotalNrEpisodes = 37 },
            new Anime { Id = 8,  Title = "Dragon Ball Z", TotalNrEpisodes = 291 },
            new Anime { Id = 9,  Title = "Fullmetal Alchemist: Brotherhood", TotalNrEpisodes = 64 },
            new Anime { Id = 10, Title = "Tokyo Revengers", TotalNrEpisodes = 24 },
            new Anime { Id = 11, Title = "Black Clover", TotalNrEpisodes = 170 },
            new Anime { Id = 12, Title = "Bleach", TotalNrEpisodes = 366 }
        };

        public IActionResult Index()
        {
            var watched = animeList.Where(a => a.HasWatched).ToList();

            ViewBag.Message = "Välkommen till Anime Tracker!";
            ViewBag.AnimeTitles = _animeTitleDal.GetAllAnimeTitles();
            int totalEpisodes = watched.Sum(a => a.TotalNrEpisodes);
            ViewBag.TotalEpisodes = totalEpisodes;
            ViewBag.Hours = totalEpisodes * 24 / 60;

            ViewData["Info"] = $"Du har sett {watched.Count} anime";
            ViewBag.LastAdded = Request.Cookies["LastAdded"];

            return View(watched);
        }

        public IActionResult Discover()
        {
            return View(animeList.Where(a => !a.HasWatched).ToList());
        }

        [HttpPost]
        public IActionResult AddToList(int id)
        {
            var anime = animeList.FirstOrDefault(a => a.Id == id);

            if (anime != null)
            {
                anime.HasWatched = true;
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Add()
        {
            var model = new AnimeViewModel();

            return View(model);
        }

        [HttpPost]
        public IActionResult Add(AnimeViewModel model)
        {
            if (!ModelState.IsValid)
            {   model.Genres = new AnimeViewModel().Genres;
                return View(model);
            }

            var anime = new Anime
            {
                Id = animeList.Max(a => a.Id) + 1,
                Title = model.Title,
                TotalNrEpisodes = model.TotalNrEpisodes,
                Genre = model.Genre,
                IsFavorite = model.IsFavorite,
                HasWatched = true
            };

            animeList.Add(anime);

            Response.Cookies.Append("LastAdded", anime.Title);

            return RedirectToAction("Index");
        }
    }
}