using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CloudRiskManagementBSI.Models
{
    public class Asset
    {
        public string Name { get; set; }
        public string AssetType { get; set; }
        public string CloudProvider { get; set; }
        public bool MFAEnabled { get; set; }
        public string NetworkExposure { get; set; } // Public / Private
        public bool EncryptionEnabled { get; set; }
        public bool BackupEnabled { get; set; }
        public bool LoggingEnabled { get; set; }
        public int BusinessCriticality { get; set; } // 1-5
        public int DataSensitivity { get; set; } // 1-5
        public List<Vulnerability> Vulnerabilities { get; set; }
    }


}
