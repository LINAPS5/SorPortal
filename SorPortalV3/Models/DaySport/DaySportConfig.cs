using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SorPortalV3.Models.DaySport
{
    [Table("day_sport_config")]
    public class DaySportConfig
    {
        [Key]
        [Column("config_id")]
        public int Config_id { get; set; }

        [Column("timedelay")]
        public int? Timedelay { get; set; }
    }
}
