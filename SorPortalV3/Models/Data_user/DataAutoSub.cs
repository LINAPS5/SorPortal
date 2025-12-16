using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SorPortalV3.Models.Data_user
{
    [Table("data_user_autosub")]
    public class DataAutoSub
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("email")]
        public string? Email { get; set; }

        [Column("role_id")]
        public int? Role_id { get; set; }

        [Column("faculty_id")]
        public string? Faculty_id { get; set; }

        [Column("position_id")]
        public int? Position_id { get; set; }

        [ForeignKey(nameof(Faculty_id))]
        public virtual DataFaculty? Faculty { get; set; }

        [ForeignKey(nameof(Role_id))]
        public virtual DataRole? Role { get; set; }

        [ForeignKey(nameof(Position_id))]
        public virtual DataPosition? Position { get; set; }
    }
}
