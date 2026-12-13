using insert_database.Models;
using Insert_Database.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace insert_database.Controllers
{
    public class HomeController : Controller
    {
        private readonly MyDBContext _DbConnection;

        public HomeController(MyDBContext db)
        {
            _DbConnection = db;
        }

        [HttpGet]
       

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SaveData(Student std)
        {

            if (ModelState.IsValid)
            {
                _DbConnection.Student.Add(std);
                _DbConnection.SaveChanges();
                return RedirectToAction("ShowData");
            }
            return View("Index",std);
        }

        [HttpGet]
        public IActionResult ShowData()
        {
            var student = _DbConnection.Student.ToList();
            return View(student);
        }

        public IActionResult DeleteData(Guid guid)

        {
            //_DbConnection.Student.Find()

            var student = _DbConnection.Student.Find(guid);
            Console.WriteLine("hello world");

            return View();
        }

    }
}
