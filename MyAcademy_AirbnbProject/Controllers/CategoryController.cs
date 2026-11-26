using Microsoft.AspNetCore.Mvc;
using MyAcademy_AirbnbProject.Dtos.CategoryDtos;

namespace MyAcademy_AirbnbProject.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult CreateCategory()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            return RedirectToAction("CategoryList");
        }
    }
}
