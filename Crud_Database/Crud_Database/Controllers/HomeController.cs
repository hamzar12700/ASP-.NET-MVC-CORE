using Crud_Database.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Crud_Database.Controllers
{
    public class HomeController : Controller
    {
       


        public IActionResult Index()
        {
            
            return View();
        }
    }
}
