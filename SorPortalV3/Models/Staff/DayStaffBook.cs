using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SorPortalV3.Models.DaySport;
using SorPortalV3.Models.Data_user;

namespace SorPortalV3.Models.Staff
{
    [Table("day_staff_book")]
    public class DayStaffBook
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("book_id")]
        public int? BookId { get; set; }   // DB อนุญาต null

        [Column("student_id_1")]
        public string? StudentId1 { get; set; }  // DB เป็น varchar

        [Column("student_id_2")]
        public string? StudentId2 { get; set; }  // DB เป็น varchar

        [Column("status")]
        public int Status { get; set; }

        [Column("show_book")]
        public bool ShowBook { get; set; }  // ✅ ตัวนี้ทำให้ CS1061 หาย

        [Column("id1_ck")]
        public bool Id1Ck { get; set; }

        [Column("id2_ck")]
        public bool Id2Ck { get; set; }

        [Column("id1_datetime")]
        public DateTime? Id1Datetime { get; set; }

        [Column("id2_datetime")]
        public DateTime? Id2Datetime { get; set; }

        // nav
        [ForeignKey(nameof(BookId))]
        public virtual DaySportBook? Book { get; set; }

        [ForeignKey(nameof(StudentId1))]
        public virtual DataUser? Owner1 { get; set; }

        [ForeignKey(nameof(StudentId2))]
        public virtual DataUser? Owner2 { get; set; }

        [ForeignKey(nameof(Status))]
        public virtual DayStaffStatus? StaffStautsShow { get; set; }
    }
}
