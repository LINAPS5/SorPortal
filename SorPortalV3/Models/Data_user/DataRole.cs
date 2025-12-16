using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SorPortalV3.Models.Data_user
{
    [Table("data_user_role")]
    public class DataRole
    {
        [Key]
        [Column("role_id")]
        public int? Role_id { get; set; }
        [Column("role_name")]
        public string? Role_name { get; set; }
        [Column("role_name2")]
        public string? Role_name2 { get; set; }
    }
}
