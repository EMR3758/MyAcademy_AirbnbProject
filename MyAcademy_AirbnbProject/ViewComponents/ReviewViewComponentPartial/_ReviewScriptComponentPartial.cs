using Microsoft.AspNetCore.Mvc;

namespace MyAcademy_AirbnbProject.ViewComponents.ReviewViewComponentPartial
{
    public class _ReviewScriptComponentPartial: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    
    }
}
