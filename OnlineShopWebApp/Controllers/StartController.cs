using Microsoft.AspNetCore.Mvc;

namespace OnlineShopWebApp.Controllers
{
    public class StartController : Controller
    {
        public IActionResult Index()
        {
            return Content("Hello Wold!");
        }

        public IActionResult Hello()
        {
            var nowTime = DateTime.Now.Hour;

            switch (nowTime)
            {
                case < 6: return Content("Доброй ночи!");
                case < 12: return Content("Доброй утро!");
                case < 18: return Content("Добрый день!");
                default: return Content("Добрый вечер!");
            }
        }
    }
}
