using Microsoft.AspNetCore.Mvc;

namespace MyAcademy_AirbnbProject.Controllers
{
    public class AdminLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
