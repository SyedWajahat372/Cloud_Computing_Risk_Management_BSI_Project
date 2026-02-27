using CloudRiskManagementBSI.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CloudRiskManagementBSI.Services
{
    public class RiskCalculationService
    {
        public RiskResult CalculateRisk(Asset asset)
        {
            // Impact Score (0-60)
            int impactScore = (asset.BusinessCriticality * 6) + (asset.DataSensitivity * 6);

            // Likelihood Score (0-40)
            int likelihoodScore = 0;
            likelihoodScore += asset.NetworkExposure == "Public" ? 10 : 0;
            likelihoodScore += asset.MFAEnabled ? 0 : 5;
            likelihoodScore += asset.EncryptionEnabled ? 0 : 10;
            likelihoodScore += asset.LoggingEnabled ? 0 : 5;
            likelihoodScore += asset.BackupEnabled ? 0 : 5;

            // Vulnerabilities high severity
            likelihoodScore += asset.Vulnerabilities
                .Where(v => v.SeverityScore >= 7)
                .Sum(v => 5);

            likelihoodScore = Math.Min(likelihoodScore, 40);

            // ============================
            // ✅ CHANGED PART STARTS HERE
            // ============================

            int rawRisk = impactScore * likelihoodScore;   // Max = 60 × 40 = 2400

            // Normalize to 0–100
            double normalizedRisk = (rawRisk / 2400.0) * 100;

            int totalScore = (int)Math.Round(normalizedRisk);

            
            // ============================

            // Risk classification
            string riskLevel;
            if (totalScore <= 25) riskLevel = "Low";
            else if (totalScore <= 50) riskLevel = "Medium";
            else if (totalScore <= 75) riskLevel = "High";
            else riskLevel = "Critical";

            return new RiskResult
            {
                AssetName = asset.Name,
                ImpactScore = impactScore,
                LikelihoodScore = likelihoodScore,
                TotalRiskScore = totalScore,
                RiskLevel = riskLevel
            };
        }

        public List<RiskResult> CalculateAll(List<Asset> assets)
        {
            return assets.Select(a => CalculateRisk(a)).ToList();
        }
    }
}
