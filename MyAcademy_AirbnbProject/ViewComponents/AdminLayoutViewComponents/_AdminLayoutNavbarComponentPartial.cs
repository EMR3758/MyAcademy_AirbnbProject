using Microsoft.AspNetCore.Mvc;

namespace MyAcademy_AirbnbProject.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutNavbarComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}