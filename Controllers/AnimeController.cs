using AnimeTracker.DAL;
using Microsoft.AspNetCore.Mvc;

namespace AnimeTracker.Controllers
{
    public class AnimeController : Controller
    {
        private readonly AnimeDal _animeDal;
        private readonly WatchListDal _watchListDal;

        public AnimeController(AnimeDal animeDal, WatchListDal watchListDal)
        {
            _animeDal = animeDal;
            _watchListDal = watchListDal;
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

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _animeDal.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
