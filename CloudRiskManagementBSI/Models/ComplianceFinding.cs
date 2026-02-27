using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CloudRiskManagementBSI.Models
{
    public class ComplianceFinding
    {
        public string AssetName { get; set; }
        public Dictionary<string, string> ComplianceStatus { get; set; } // Control Area -> Compliant / Non-Compliant
        public Dictionary<string, List<string>> Explanations { get; set; } // Control Area -> List of explanations
    }


}
