using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SorPortalV3.Models.Data_user
{
    [Table("data_user_position")]
    public class DataPosition
    {
        [Key]
        [Column("position_id")]
        public int? Position_id { get; set; }
        [Column("position_name")]
        public string? Position_name { get; set; }
    }
}
