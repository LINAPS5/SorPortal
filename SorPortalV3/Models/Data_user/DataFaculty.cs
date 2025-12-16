using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SorPortalV3.Models.Data_user
{
    [Table("data_user_faculty")]
    public class DataFaculty
    {
        [Key]
        [Column("faculty_id")]
        public string? Faculty_id { get; set; }
        [Column("faculty_name")]
        public string? Faculty_name { get; set; }
    }
}
