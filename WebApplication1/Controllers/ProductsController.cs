using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Detail(int id)
        {
            return Content(id.ToString(),"text/html");
        }
        public IActionResult SearchByCategory(int categoryId)
        {
            return Content($"Product wih categoryId {categoryId}");
        }
        public IActionResult SearchByCategoryAndPrice(int id, decimal price)
        {
            return Content($"Product wih categoryId {id} and price:{price}");
        }
    }
}
