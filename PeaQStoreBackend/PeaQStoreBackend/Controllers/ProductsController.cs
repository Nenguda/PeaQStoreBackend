using Microsoft.AspNetCore.Mvc;

namespace PeaQStoreBackend.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
