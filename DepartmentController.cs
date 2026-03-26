using Microsoft.AspNetCore.Mvc;

public class DepartmentController : Controller
{
    // 1. ShowAll (GET)
    public IActionResult Index()
    {
        return View(); // هنا المفروض ترجعي لستة الأقسام
    }

    // 2. ShowDetails (GET)
    public IActionResult Details(int id)
    {
        return View();
    }

    // 3. Add (GET & POST)
    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(Department dept)
    {
        // logic الحفظ هنا
        return RedirectToAction("Index");
    }

    // 4. الـ Action المطلوب في التاسك (ViewModel)
    public IActionResult GetDeptInfo()
    {
        // داتا وهمية للتجربة (Static Data)
        var vm = new DeptDetailsVM
        {
            DeptName = "Software Engineering",
            DeptState = 60 > 50 ? "Main" : "Branch", // لو العدد > 50
            SeniorStudents = new List<string> { "Nada", "Ahmed" } // دول اللي سنهم > 25
        };
        return View(vm);
    }
}