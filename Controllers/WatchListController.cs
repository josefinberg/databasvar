using AnimeTracker.DAL;
using Microsoft.AspNetCore.Mvc;

namespace AnimeTracker.Controllers
{
    public class WatchListController : Controller
    {
        private readonly WatchListDal _watchListDal;

        public WatchListController(WatchListDal watchListDal)
        {
            _watchListDal = watchListDal;
        }

        public IActionResult Index()
        {
            return View(_watchListDal.GetAll());
        }

        [HttpPost]
        public IActionResult UpdateWatchedEpisodes(int watchListId, int watchedEpisodes)
        {
            _watchListDal.UpdateWatchedEpisodes(watchListId, watchedEpisodes);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int watchListId)
        {
            _watchListDal.Remove(watchListId);
            return RedirectToAction("Index");
        }
    }
}
