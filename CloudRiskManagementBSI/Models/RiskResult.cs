using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CloudRiskManagementBSI.Models
{
    public class RiskResult
    {
        public string AssetName { get; set; }
        public int ImpactScore { get; set; }
        public int LikelihoodScore { get; set; }
        public int TotalRiskScore { get; set; }
        public string RiskLevel { get; set; } // Low, Medium, High, Critical
    }

}
