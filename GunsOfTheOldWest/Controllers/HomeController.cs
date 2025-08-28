using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GunsOfTheOldWest.Models;
using GunsOfTheOldWest.Services;
using Microsoft.AspNetCore.Mvc;

namespace GunsOfTheOldWest.Controllers
{
    public class HomeController : Controller
    {
        private readonly GameService _game;

        public HomeController(GameService game)
        {
            _game = game;
        }

        public IActionResult Index()
        {
            ViewBag.Bullets = _game.Bullets;
            return View();
        }

        [HttpPost]
        public IActionResult Fire()
        {
            if (_game.Fire(out bool hit))
            {
                if (hit)
                    return RedirectToAction("Winnaar");
            }
            else
            {
                return RedirectToAction("Reload");
            }

            return RedirectToAction("Index");
        }

        public IActionResult Winnaar()
        {
            return View();
        }

        public IActionResult Reload()
        {
            return View();
        }

        [HttpPost]
        public IActionResult BuyBullets(int amount)
        {
            _game.AddBullets(amount);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult SubmitWinner(WinnerModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Winnaar", model); 
            }

            return View("Samenvatting", model); 
        }

    }
}