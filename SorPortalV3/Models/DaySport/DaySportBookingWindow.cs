using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SorPortalV3.Models.DaySport
{
    [Table("day_sport_booking_window")]
    public class DaySportBookingWindow
    {
        [Key]
        [Column("sport_id")]
        [ForeignKey(nameof(Sport))]
        public int SportId { get; set; }

        [Column("open_at", TypeName = "timestamp without time zone")]
        public DateTime? OpenAt { get; set; }

        [Column("close_at", TypeName = "timestamp without time zone")]
        public DateTime? CloseAt { get; set; }

        public virtual DaySportName? Sport { get; set; }
    }
}
