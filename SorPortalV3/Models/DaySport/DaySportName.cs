using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SorPortalV3.Models.DaySport
{
    [Table("day_sport_name")]
    public class DaySportName
    {
        [Key]
        [Column("sport_id")]
        public int Sport_id { get; set; }

        [Column("sport_name")]
        public string? Sport_name { get; set; }
    }
}
