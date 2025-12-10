using System.Diagnostics;
using _243557_Design_Bio_Data_Lab_13.Models;
using Microsoft.AspNetCore.Mvc;

namespace _243557_Design_Bio_Data_Lab_13.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult BioData()
        {
            
            return View();
        }

        public IActionResult Registration()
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
