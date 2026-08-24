using System.ComponentModel.DataAnnotations;

namespace IrongridApi.Models.DTOs
{
    public class GetAssetDto
    {
        public int Id { get; set; }
        public int UnitId { get; set; }
        public string AssetSerial { get; set; } = string.Empty;
        public string AssetType { get; set; } = string.Empty;
    }
}
