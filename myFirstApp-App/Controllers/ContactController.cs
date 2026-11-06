using Microsoft.AspNetCore.Mvc;
using myFirstApp_App.Models;

namespace myFirstApp_App.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SaveData(Order order)
        {
            //var Username = HttpContext.Request.Form["username"].ToString();
            //var Email = HttpContext.Request.Form["email"].ToString();
            //var Password = HttpContext.Request.Form["password"].ToString();
            //TempData["Name"] = user;
            //TempData["Email"] = email;
            //TempData["Password"] = password;
            TempData["Username"] = order.Username;
            TempData["Email"] = order.Email;
            TempData["Password"] = order.Password;
            return View("Result");
        }


       




    }
}
