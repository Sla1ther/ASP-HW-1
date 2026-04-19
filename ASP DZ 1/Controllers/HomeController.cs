using ASP_DZ_1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ASP_DZ_1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult RandomNumbers()
        {
            Random random = new Random();
            List<int> numbers = new List<int>();

            for (int i = 0; i < 5; i++)
            {
                numbers.Add(random.Next(1, 51));
            }

            ViewBag.Numbers = numbers;
            return View();
        }

            public IActionResult Privacy()
            {
                return View();
            }

            [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
            public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
