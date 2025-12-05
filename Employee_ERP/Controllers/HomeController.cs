using Microsoft.AspNetCore.Mvc;

namespace Employee_ERP.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
