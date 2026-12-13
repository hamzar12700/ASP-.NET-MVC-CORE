using Crud_Database.Models;
using Microsoft.AspNetCore.Mvc;

namespace Crud_Database.Controllers
{
    public class StudentController : Controller
    {

        private MyDBContext _DatabaseConnection;
        public StudentController(MyDBContext myDB)
        {
            _DatabaseConnection = myDB;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ShowData()
        {
            var stdData = _DatabaseConnection.Student.ToList();
            return View(stdData);
        }
    }
}
