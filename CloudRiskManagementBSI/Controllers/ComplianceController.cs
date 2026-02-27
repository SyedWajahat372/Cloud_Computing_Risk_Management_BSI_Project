using CloudRiskManagementBSI.Models;
using CloudRiskManagementBSI.Services;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using System.Web.Mvc;

namespace CloudRiskManagementBSI.Controllers
{
    public class ComplianceController : Controller
    {
        public ActionResult Index()
        {
            // Read JSON file
            var jsonPath = Server.MapPath("~/Data/assets.json");
            var json = System.IO.File.ReadAllText(jsonPath);

            // Deserialize using Newtonsoft.Json
            var assets = JsonConvert.DeserializeObject<List<Asset>>(json);

            // Evaluate compliance
            var service = new ComplianceService();
            var findings = service.EvaluateAll(assets);

            // Pass findings to the view
            return View(findings);
        }
    }
}
