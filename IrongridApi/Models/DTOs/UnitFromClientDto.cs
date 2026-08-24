using System.ComponentModel.DataAnnotations;

namespace IrongridApi.Models.DTOs
{
    public class UnitFromClientDto
    {
        [StringLength(255, ErrorMessage = "Invalid UnitName length. " +
            "its shod be less then 255 nots")]
        public string UnitName { get; set; } = string.Empty;

        [StringLength(255, ErrorMessage = "Invalid Sector length. " +
            "its shod be less then 255 nots")]
        public string Sector { get; set; } = string.Empty;
    }
}
