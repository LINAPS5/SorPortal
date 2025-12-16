using Microsoft.EntityFrameworkCore;
using SorPortalV3.Models.Data_user;
using SorPortalV3.Models.DaySport;
using SorPortalV3.Models.Log;
using SorPortalV3.Models.Staff;


namespace SorPortalV3.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : DbContext(options)
    {
        public DbSet<DataUser> DataUser { get; set; } = null!;
        public DbSet<DataFaculty> DataFaculties { get; set; } = null!;
        public DbSet<DataRole> DataRoles { get; set; } = null!;
        public DbSet<DataPosition> DataPositions { get; set; } = null!;
        public DbSet<DataAutoSub> DataAutoSubs { get; set; } = null!;

        //ส่วนข้อมูลกีฬา
        public DbSet<DaySportBook> DaySportBooks { get; set; } = null!;
        public DbSet<DaySportBookingWindow> DaySportBookingWindows { get; set; } = null!;
        public DbSet<DaySportConfig> DaySportConfig { get; set; } = null!;
        public DbSet<DaySportDate> DaySportDates { get; set; } = null!;
        public DbSet<DaySportField> DaySportField { get; set; } = null!;
        public DbSet<DaySportName> DaySportNames { get; set; } = null!;
        public DbSet<DaySportNotice> DaySportNotices { get; set; } = null!;
        public DbSet<DaySportStatus> DaySportStatuses { get; set; } = null!;
        public DbSet<DaySportTime> DaySportTimes { get; set; } = null!;
        public DbSet<DaySportQuota> DaySportQuotas { get; set; } = null!;

        // Logging
        public DbSet<Logbooking> Logbookings { get; set; } = null!;
        public DbSet<Loguser> Logusers { get; set; } = null!;

        // staff
        public DbSet<DayStaffBook> DayStaffBooks { get; set; } = null!;
        public DbSet<DayStaffStatus> DayStaffStatuses { get; set; } = null!;


    }
}
