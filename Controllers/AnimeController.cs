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

        public IActionResult Index()
        {
            return View(_animeDal.GetAllAnime());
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
