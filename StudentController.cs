using Microsoft.AspNetCore.Mvc;

namespace task3c_.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
