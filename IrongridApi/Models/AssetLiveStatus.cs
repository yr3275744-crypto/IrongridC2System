using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace IrongridApi.Models
{
    public class AssetLiveStatus
    {
        [Key]
        public int AssetId { get; set; }

        [StringLength(255)]
        public string AssetType { get; set; } = string.Empty;

        [StringLength(255)]
        public string RawValue { get; set; } = string.Empty;

        [StringLength(255)]
        [AllowedValues([
            "Stable",
        "Warning"
            ])]
        public string ProcessedStatus { get; set; } = string.Empty;
        public bool IsVerified { get; set; }
        public DateTime LastUpdate { get; set; }
        public Asset Asset { get; set; } = null!;
    }
}
