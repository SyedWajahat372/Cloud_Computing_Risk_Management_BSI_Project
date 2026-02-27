using CloudRiskManagementBSI.Models;
using CloudRiskManagementBSI.Services;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Web.Mvc;

namespace CloudRiskManagementBSI.Controllers
{
    public class RiskController : Controller
    {
        public ActionResult Index()
        {
            var json = System.IO.File.ReadAllText(Server.MapPath("~/Data/assets.json"));
            var assets = JsonSerializer.Deserialize<List<Asset>>(json);

            var service = new RiskCalculationService();
            var results = service.CalculateAll(assets);

            return View(results);
        }
    }
}
