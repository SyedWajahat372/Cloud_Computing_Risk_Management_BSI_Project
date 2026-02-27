using CloudRiskManagementBSI.Models;
using CloudRiskManagementBSI.Services;
using Newtonsoft.Json;  // << use this
using System.Collections.Generic;
using System.IO;
using System.Web.Mvc;

namespace CloudRiskManagementBSI.Controllers
{
    public class DashboardController : Controller
    {
        public ActionResult Index()
        {
            var json = System.IO.File.ReadAllText(Server.MapPath("~/Data/assets.json"));
            // Use Newtonsoft.Json instead of System.Text.Json
            var assets = JsonConvert.DeserializeObject<List<Asset>>(json);

            var complianceService = new ComplianceService();
            var complianceFindings = complianceService.EvaluateAll(assets);

            var riskService = new RiskCalculationService();
            var riskResults = riskService.CalculateAll(assets);

            var model = new DashboardViewModel
            {
                ComplianceFindings = complianceFindings,
                RiskResults = riskResults
            };

            return View(model);
        }
    }

    public class DashboardViewModel
    {
        public List<ComplianceFinding> ComplianceFindings { get; set; }
        public List<RiskResult> RiskResults { get; set; }
    }
}
