using System.Diagnostics;
using FinalCalisma.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; // En üste ekle


namespace FinalCalisma.Controllers
{



    [Authorize] // ÝÞTE YETKÝLENDÝRME BU! Giriþ yapmayan buraya giremez, Login'e atýlýr.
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

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        //[Authorize(Roles = "Admin")] // Sadece rolü "Admin" olanlar bu butona týklayýp silebilir
        //public IActionResult Sil(int id)
        //{
        //    // silme kodlarý...
        //    return RedirectToAction("Index");
        //}
    }
}
