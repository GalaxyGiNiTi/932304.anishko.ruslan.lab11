
using CalculatorApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Xml.Linq;

namespace CalculatorApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly Random _random = new Random();
        private int num1;
        private int num2;
        private string add;
        private string sub;
        private string mul;
        private string div;

        public HomeController()
        {
            num1 = _random.Next(-300, 300);
            num2 = _random.Next(-300, 300);

            add = $"{num1 + num2}";
            sub = $"{num1 - num2}";
            mul = $"{num1 * num2}";
            div = "N/A";

            if (num2 != 0)
            {
                div = $"{(double)num1 / num2}";
            }
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ModelCalc()
        {
            var model = new CalculationModel
            {
                Number1 = num1,
                Number2 = num2,
                Addition = add,
                Subtraction = sub,
                Multiplication = mul,
                Division = div
            };

            return View(model);
        }

        public IActionResult ViewDataCalc()
        {
            ViewData["Number1"] = num1;
            ViewData["Number2"] = num2;
            ViewData["Addition"] = add;
            ViewData["Subtraction"] = sub;
            ViewData["Multiplication"] = mul;
            ViewData["Division"] = div;

            return View();
        }

        public IActionResult ViewBagCalc()
        {
            ViewBag.Number1 = num1;
            ViewBag.Number2 = num2;
            ViewBag.Addition = add;
            ViewBag.Subtraction = sub;
            ViewBag.Multiplication = mul;
            ViewBag.Division = div;

            return View();
        }

        public IActionResult ServiceInjectionCalc()
        {
            var model = new CalculationModel
            {
                Number1 = num1,
                Number2 = num2,
                Addition = add,
                Subtraction = sub,
                Multiplication = mul,
                Division = div
            };

            return View(model);
        }
    }
}
