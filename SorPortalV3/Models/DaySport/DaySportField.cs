using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SorPortalV3.Models.DaySport
{
    [Table("day_sport_field")]
    public class DaySportField
    {
        [Key]
        [Column("field_id")]
        public int Field_id { get; set; }

        [Column("field_name")]
        public string? Field_name { get; set; }

        [Column("field_comment")]
        public string? Field_comment { get; set; }
    }
}
