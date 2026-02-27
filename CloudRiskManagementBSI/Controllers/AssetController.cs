using CloudRiskManagementBSI.Models;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using System.Web.Mvc;

namespace CloudRiskManagementBSI.Controllers
{
    public class AssetController : Controller
    {
        public ActionResult Index()
        {
            var json = System.IO.File.ReadAllText(Server.MapPath("~/Data/assets.json"));
            // Use Newtonsoft.Json instead of System.Text.Json
            var assets = JsonConvert.DeserializeObject<List<Asset>>(json);
            return View(assets);

        }
    }
}
