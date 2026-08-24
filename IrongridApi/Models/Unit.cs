using System.ComponentModel.DataAnnotations;

namespace IrongridApi.Models
{
    public class Unit
    {
        [Key]
        public int Id { get; set; }

        [StringLength(255, ErrorMessage = "Invalid UnitName length. " +
            "its shod be less then 255 nots")]
        public string UnitName { get; set; } = string.Empty;

        [StringLength(255, ErrorMessage = "Invalid Sector length. " +
            "its shod be less then 255 nots")]
        public string Sector { get; set; } = string.Empty;
        public IEnumerable<Asset> Assets { get; set; } = new List<Asset>();
    }
}
