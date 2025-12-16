// Models/DaySport/DaySportNotice.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SorPortalV3.Models.DaySport
{
    [Table("day_sport_notice")]
    public class DaySportNotice
    {
        [Key]
        [Column("notice_id")]
        public int NoticeId { get; set; }

        [Column("sport_id")]
        public int SportId { get; set; }

        [Column("title")]
        public string? Title { get; set; }

        [Column("message")]
        public string Message { get; set; } = null!;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at", TypeName = "timestamp without time zone")]
        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(SportId))]
        public virtual DaySportName? Sport { get; set; }
    }
}
