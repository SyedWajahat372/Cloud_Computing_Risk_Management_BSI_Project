using CloudRiskManagementBSI.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CloudRiskManagementBSI.Services
{
    public class ComplianceService
    {
        // Define dynamic rules
        private List<(Func<Asset, bool> Condition, string ControlArea, int Weight, string Explanation)> rules =
            new List<(Func<Asset, bool>, string, int, string)>
        {
          // 1. Admin Access Path (ZTNA, SSO, No Open Admin Ports)
    (a => a.MFAEnabled,
     "Access Control & IAM",
     20,
     "Admin access must use MFA to prevent unauthorized privileged access"),

    // 2. Public Zone (Only Load Balancer Exposed, all others Private)
    (a => a.NetworkExposure == "Private" || a.NetworkExposure == "LoadBalancer",
     "Network Security",
     20,
     "Assets must be private. Only the Load Balancer is allowed to be publicly exposed"),

    // 3. Private Data Zone (Managed DB, No Public Endpoint)
    (a => a.EncryptionEnabled,
     "Data Protection",
     10,
     "Sensitive data must be encrypted at rest and in transit"),

    // 4. Private Data Zone + Backup Systems
    (a => a.BackupEnabled,
     "Data Protection",
     10,
     "Critical systems must have regular backups for recovery and availability"),

    // 5. Vulnerability Scanning Across All Zones
    (a => !a.Vulnerabilities.Any(v => v.SeverityScore >= 7),
     "Vulnerability Management",
     20,
     "High severity vulnerabilities must be patched or mitigated"),

    // 6. On-Prem Log Collector + Cloud Monitoring
    (a => a.LoggingEnabled,
     "Monitoring & Detection",
     20,
     "Security logging must be enabled for monitoring, auditing, and incident response")

    };

        // Evaluate single asset dynamically
        public ComplianceFinding EvaluateCompliance(Asset asset)
        {
            var scores = new Dictionary<string, int>();
            var explanations = new Dictionary<string, List<string>>();

            foreach (var rule in rules)
            {
                if (!scores.ContainsKey(rule.ControlArea))
                    scores[rule.ControlArea] = 0;
                if (!explanations.ContainsKey(rule.ControlArea))
                    explanations[rule.ControlArea] = new List<string>();

                if (rule.Condition(asset))
                    scores[rule.ControlArea] += rule.Weight;
                else
                    explanations[rule.ControlArea].Add(rule.Explanation);
            }

            // Determine compliance based on weighted score
            var compliance = new Dictionary<string, string>();
            foreach (var kvp in scores)
            {
                var maxScore = rules.Where(r => r.ControlArea == kvp.Key).Sum(r => r.Weight);
                var percent = ((double)kvp.Value / maxScore) * 100;

                if (percent >= 90)
                    compliance[kvp.Key] = "Compliant";
                else if (percent >= 70)
                    compliance[kvp.Key] = "Partially Compliant";
                else
                    compliance[kvp.Key] = "Non-Compliant";
            }

            return new ComplianceFinding
            {
                AssetName = asset.Name,
                ComplianceStatus = compliance,
                Explanations = explanations
            };
        }

        // Evaluate all assets
        public List<ComplianceFinding> EvaluateAll(List<Asset> assets)
        {
            return assets.Select(a => EvaluateCompliance(a)).ToList();
        }
    }
}
