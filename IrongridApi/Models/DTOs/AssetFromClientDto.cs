using System.ComponentModel.DataAnnotations;

namespace IrongridApi.Models.DTOs
{
    public class AssetFromClientDto
    {
        public int UnitId { get; set; }

        [StringLength(255)]
        public string AssetSerial { get; set; } = string.Empty;

        [StringLength(255)]
        public string AssetType { get; set; } = string.Empty;
    }
}
