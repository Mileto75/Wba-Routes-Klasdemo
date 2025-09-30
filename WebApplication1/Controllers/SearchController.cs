using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class SearchController : Controller
    {
        public IActionResult ById(int id)
        {
            return Content($"Product with id:{id}");
        }
        public IActionResult ByName(string needle)
        {
            return Content($"Product with id:{needle}");
        }
    }
}
