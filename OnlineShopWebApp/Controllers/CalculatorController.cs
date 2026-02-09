using Microsoft.AspNetCore.Mvc;

namespace OnlineShopWebApp.Controllers
{
    public class CalculatorController : Controller
    {
        public string Index(double numb1, double numb2, string operation = "")
        {
            switch (operation)
            {
                case "%2B": return Convert.ToString(numb1 + numb2);
                case "-": return Convert.ToString(numb1 - numb2);
                case "*": return Convert.ToString(numb1 * numb2);
                case "/": return Convert.ToString(numb1 / numb2);
                case "": return Convert.ToString(numb1 + numb2);
                default: return "Вы использовали недопустимый символ для операции. Допустимые символы: '+', '-', '*', '/'";
            }
        }
    }
}
