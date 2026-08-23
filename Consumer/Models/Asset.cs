using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consumer.Models
{
    public class Asset
    {
        [Key]
        public int Id { get; set; }
        public int UnitId { get; set; }

        [StringLength(255)]
        public string AssetSerial { get; set; } = string.Empty;

        [StringLength(255)]
        public string AssetType { get; set; } = string.Empty;
        public Unit Unit { get; set; } = null!;
        public AssetLiveStatus? AssetLiveStatus { get; set; }
    }
}
