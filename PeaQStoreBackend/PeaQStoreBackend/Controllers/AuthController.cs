using Microsoft.AspNetCore.Mvc;

namespace PeaQStoreBackend.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
