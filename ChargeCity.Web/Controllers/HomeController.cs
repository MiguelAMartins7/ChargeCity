using System.Globalization;
using ChargeCity.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ChargeCity.Web.Controllers;

public sealed class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index(string capacity = "60", string current = "40", string target = "100", string power = "7.2", string tariff = "0.90")
    {
        static bool Parse(string value, out double number) =>
            double.TryParse(value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out number);
        ChargingSession? result = null;
        if (Parse(capacity, out var c) && Parse(current, out var a) &&
            Parse(target, out var t) && Parse(power, out var p) && Parse(tariff, out var r))
        {
            var session = new ChargingSession(c, a, t, p, r);
            if (session.IsValid) result = session;
        }
        return View(new SimulatorView(capacity, current, target, power, tariff, result,
            result is null ? "Confira os valores: a carga desejada deve ser maior ou igual à atual e a potência deve ser positiva." : null));
    }
}
