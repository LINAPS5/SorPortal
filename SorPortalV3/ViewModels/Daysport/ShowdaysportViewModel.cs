namespace SorPortalV3.ViewModels.Daysport
{
    public class ShowdaysportViewModel
    {
        public int BookId { get; set; }        // จาก Book_id (int)

        public int? SportId { get; set; }      // จาก Sport_id (int?)
        public int? FieldId { get; set; }      // จาก Field_id
        public int? DateId { get; set; }       // จาก Date_id
        public int? TimeId { get; set; }       // จาก Time_id

        public string? StudentId { get; set; } // จาก Student_id
        public string? FacultyId { get; set; } // จาก Faculty_id

        public DateTime? TimeUpDate { get; set; } // จาก Time_up_date

        public bool ShowBookoder { get; set; }    // จาก Show_bookoder
        public int? Status { get; set; }          // จาก Status (int?)

        // เอาไว้โชว์ชื่อ/ข้อความ
        public string? SportName { get; set; }
        public string? FieldName { get; set; }
        public string? DateText { get; set; }
        public string? TimeText { get; set; }
        public string? StatusText { get; set; }
    }
}
