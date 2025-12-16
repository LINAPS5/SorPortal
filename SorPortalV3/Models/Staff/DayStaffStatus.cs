using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SorPortalV3.Models.Staff
{
    [Table("day_staff_status")]
    public class DayStaffStatus
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("status")]
        public string? StatusName { get; set; }
    }
}
