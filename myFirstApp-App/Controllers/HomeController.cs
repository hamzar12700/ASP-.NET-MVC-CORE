using Microsoft.AspNetCore.Mvc;
using myFirstApp_App.Models;
using System.Diagnostics;

namespace myFirstApp_App.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            TempData["Name"] = "Hamza Raza";
            TempData.Keep();
            return View();
        }

            
        

    }
}
