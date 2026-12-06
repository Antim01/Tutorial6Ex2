using Microsoft.AspNetCore.Mvc;

namespace Tutorial6Ex2.Controllers
{
    public class MyIDController : Controller
    {
        public IActionResult DescribeMySelf()
        {
            return View();
        }
    }
}
