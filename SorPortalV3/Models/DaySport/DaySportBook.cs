using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Npgsql.Internal.Postgres;
using SorPortalV3.Models.Data_user;

namespace SorPortalV3.Models.DaySport
{
    [Table("day_sport_book")]
    public class DaySportBook
    {
        [Key]
        [Column("book_id")]
        public int Book_id { get; set; }

        [Column("sport_id")]
        public int? Sport_id { get; set; }

        [Column("field_id")]
        public int? Field_id { get; set; }

        [Column("date_id")]
        public int? Date_id { get; set; }

        [Column("time_id")]
        public int? Time_id { get; set; }

        [Column("student_id")]
        public string? Student_id { get; set; }

        [Column("faculty_id")]
        public string? Faculty_id { get; set; }

        [Column("time_up_date", TypeName = "timestamp without time zone")]
        public DateTime? Time_up_date { get; set; }

        [Column("show_bookoder")]
        public bool Show_bookoder { get; set; }

        [Column("book_status")]
        public int? Status { get; set; }

        [ForeignKey(nameof(Sport_id))]
        public virtual DaySportName? Sport { get; set; }

        [ForeignKey(nameof(Field_id))]
        public virtual DaySportField? Field { get; set; }

        [ForeignKey(nameof(Date_id))]
        public virtual DaySportDate? Date { get; set; }

        [ForeignKey(nameof(Time_id))]
        public virtual DaySportTime? Time { get; set; }

        [ForeignKey(nameof(Student_id))]
        public virtual DataUser? StudentId { get; set; }

        [ForeignKey(nameof(Faculty_id))]
        public virtual DataFaculty? FacultyId { get; set; }

        [ForeignKey(nameof(Status))]
        public virtual DaySportStatus? StatusText { get; set; }

        //[Column("reserved_at",TypeName = "timestamp without time zone")]
        //public DateTime? ReservedAt { get; set; }   // เวลาที่เริ่มจอง
        //[Column("expire_at",TypeName = "timestamp without time zone")]
        //public DateTime? ExpireAt { get; set; }     // เวลาที่หมดอายุ
    }
}
