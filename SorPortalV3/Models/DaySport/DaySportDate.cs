using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SorPortalV3.Models.DaySport
{
    [Table("day_sport_date")]
    public class DaySportDate
    {
        [Key]
        [Column("date_id")]
        public int Date_id { get; set; }

        [Column("date_show")]
        public string? Date_show { get; set; }

        [Column("date", TypeName = "timestamp without time zone")]
        public DateTime? Date { get; set; }
    }
}
