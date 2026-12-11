using AnimeTracker.DAL;
using AnimeTracker.Models;
using Microsoft.AspNetCore.Mvc;

namespace AnimeTracker.Controllers
{
    public class AnimeController : Controller
    {
        private readonly AnimeDal _animeDal;
        private readonly WatchListDal _watchListDal;
        private readonly GenreDal _genreDal;

        public AnimeController(AnimeDal animeDal, WatchListDal watchListDal, GenreDal genreDal)
        {
            _animeDal = animeDal;
            _watchListDal = watchListDal;
            _genreDal = genreDal;
        }

    public IActionResult Index(string? searchTerm, int? genreId, string? sortOrder)
    {
        List<Anime> animeList = string.IsNullOrWhiteSpace(searchTerm)
            ? _animeDal.GetAllAnime()
            : _animeDal.SearchAnimeByTitle(searchTerm);

        if (genreId.HasValue)
        {
            animeList = animeList
                .Where(a => a.Genres.Any(g => g.Id == genreId.Value))
                .ToList();
        }

        animeList = sortOrder switch
        {
            "title_desc"   => animeList.OrderByDescending(a => a.Title).ToList(),
            "episodes_asc" => animeList.OrderBy(a => a.TotalNrEpisodes).ToList(),
            "episodes_desc" => animeList.OrderByDescending(a => a.TotalNrEpisodes).ToList(),
            _              => animeList.OrderBy(a => a.Title).ToList()
        };

        ViewBag.Genres = _genreDal.GetAll();
        ViewBag.SearchTerm = searchTerm;
        ViewBag.SelectedGenreId = genreId;
        ViewBag.SortOrder = sortOrder;

        return View(animeList);
    }

        public IActionResult Discover()
        {
            return View(_animeDal.GetUnwatchedAnime());
        }

        [HttpPost]
        public IActionResult AddToList(int id)
        {
            _watchListDal.Add(id);
            return RedirectToAction("Discover");
        }

        [HttpGet]
        public IActionResult Add()
        {
            AnimeViewModel model = new AnimeViewModel
            {
                AllGenres = _genreDal.GetAll()
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Add(AnimeViewModel model)
        {
            List<Genre> allGenres = _genreDal.GetAll();

            if (!ModelState.IsValid)
            {
                model.AllGenres = allGenres;
                return View(model);
            }

            Anime anime = new Anime
            {
                Title = model.Title,
                TotalNrEpisodes = model.TotalNrEpisodes,
                Genres = allGenres.Where(genre => model.SelectedGenreIds.Contains(genre.Id)).ToList()
            };
            _animeDal.Create(anime);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Anime? anime = _animeDal.GetById(id);
            if (anime == null)
            {
                return NotFound();
            }

            AnimeViewModel model = new AnimeViewModel
            {
                Id = anime.Id,
                Title = anime.Title,
                TotalNrEpisodes = anime.TotalNrEpisodes,
                AllGenres = _genreDal.GetAll(),
                SelectedGenreIds = anime.Genres.Select(g => g.Id).ToList()
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(AnimeViewModel model)
        {
            List<Genre> allGenres = _genreDal.GetAll();
            if (!ModelState.IsValid)
            {
                model.AllGenres = _genreDal.GetAll();
                return View(model);
            }

            Anime anime = new Anime
            {
                Id = model.Id,
                Title = model.Title,
                TotalNrEpisodes = model.TotalNrEpisodes,
                Genres = allGenres.Where(genre => model.SelectedGenreIds.Contains(genre.Id)).ToList()
            };
            _animeDal.Update(anime);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _animeDal.Delete(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Search(string searchTerm)
        {
           var animeList = _animeDal.SearchAnimeByTitle(searchTerm);
            return View("Index", animeList);
        }
        public IActionResult Stats()
        {
            return View(_genreDal.GetAnimeCountPerGenre());
        }
    }
}
