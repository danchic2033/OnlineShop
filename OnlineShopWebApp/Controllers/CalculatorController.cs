using Microsoft.AspNetCore.Mvc;

namespace OnlineShopWebApp.Controllers
{
    public class CalculatorController : Controller
    {
        public IActionResult Index(double numb1, double numb2)
        {
            return Content(Convert.ToString(numb1 + numb2));
        }
    }
}
