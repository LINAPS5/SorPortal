using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SorPortalV3.Models.Data_user;

namespace SorPortalV3.Models.DaySport
{
    [Table("day_sport_quota")]
    [PrimaryKey(nameof(Faculty_id), nameof(Sport_id))]
    public class DaySportQuota
    {

        [Column("faculty_id")]
        public string Faculty_id { get; set; } = null!;

        [Column("sport_id")]
        public int Sport_id { get; set; }

        [Column("quota")]
        public int? Quota { get; set; }

        [ForeignKey(nameof(Faculty_id))]
        public virtual DataFaculty? Faculty { get; set; }

        [ForeignKey(nameof(Sport_id))]
        public virtual DaySportName? Sport { get; set; }

    }
}
