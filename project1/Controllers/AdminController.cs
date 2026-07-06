using Microsoft.AspNetCore.Mvc;

namespace project1.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}