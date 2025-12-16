using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SorPortalV3.Models.DaySport
{
    [Table("day_sport_status")]
    public class DaySportStatus
    {
        [Key]
        [Column("status_id")]
        public int Status_id { get; set; }

        [Column("status_name")]
        public string? Status_name { get; set; }
    }
}
