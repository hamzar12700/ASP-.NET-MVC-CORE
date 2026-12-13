using DataAnnotation.Models;
using Microsoft.AspNetCore.Mvc;
using WebApplication14.Models;

namespace DataAnnotation.Controllers
{
    public class HamzaController : Controller
    {
        public IActionResult Show()
        {
            return View();
        }

        public IActionResult SaveData(Student std)
        {
            //string username = HttpContext.Request.Form["username"].ToString();
            //string email = HttpContext.Request.Form["email"].ToString();
            //string password= HttpContext.Request.Form["password"].ToString();
            if (ModelState.IsValid)
            {
                return RedirectToAction("Result");
            }else
            {
                return View("Show", std);
            }
            //ViewBag.Username = std.Username;
            //ViewBag.email = std.Email;
            //ViewBag.password = std.Password;
            //return View("Result");
        }

        public IActionResult Result()
        {
            return View();
        }

        public IActionResult MyData()
        {

            List<Data> values = new List<Data>()
            {
                new Data { Id = 1 , Name = "Hamza Raza" , Description = "12"},
                new Data { Id = 2 , Name = "Hamza Raza" ,Description = "12"},
                new Data { Id = 3 , Name = "Hamza Raza" , Description = "12"},
                new Data { Id = 4 , Name = "Hamza Raza" , Description = "12"},
                new Data { Id = 5 , Name = "Hamza Raza" , Description = "12"},
                new Data { Id = 6 , Name = "Hamza Raza" , Description = "12"},
                new Data { Id = 7 , Name = "Hamza Raza" , Description = "12"}
            };
            return View(values);
        }
    }
}
