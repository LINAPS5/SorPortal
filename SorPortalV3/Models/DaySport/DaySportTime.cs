using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SorPortalV3.Models.DaySport
{
    [Table("day_sport_time")]
    public class DaySportTime
    {
        [Key]
        [Column("time_id")]
        public int Time_id { get; set; }

        [Column("time_show")]
        public string? Time_show { get; set; }

        [Column("time_start")]
        public TimeOnly? Time_start { get; set; }

        [Column("time_end")]
        public TimeOnly? Time_end { get; set; }
    }
}
