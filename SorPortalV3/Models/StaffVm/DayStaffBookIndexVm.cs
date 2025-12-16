using Microsoft.AspNetCore.Mvc.Rendering;

namespace SorPortalV3.Models.StaffVm
{
    public class DayStaffBookRowVm
    {
        public int Id { get; set; }
        public int? BookId { get; set; }

        public string? SportName { get; set; }
        public string? FieldName { get; set; }
        public string? DateShow { get; set; }
        public string? TimeShow { get; set; }

        public string? BookerStudentId { get; set; }
        public string? BookerName { get; set; }

        public int Status { get; set; }
        public string? StatusName { get; set; }

        public bool ShowBook { get; set; }
        public bool Id1Ck { get; set; }
        public bool Id2Ck { get; set; }
        public DateTime? Id1Datetime { get; set; }
        public DateTime? Id2Datetime { get; set; }

        public string? Staff1 { get; set; }
        public string? Staff2 { get; set; }
    }

    public class DayStaffBookIndexVm
    {
        public int? FilterSportId { get; set; }
        public int? FilterDateId { get; set; }
        public int? FilterStatus { get; set; }

        public List<SelectListItem> SportOptions { get; set; } = new();
        public List<SelectListItem> DateOptions { get; set; } = new();
        public List<SelectListItem> StatusOptions { get; set; } = new();

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        public List<DayStaffBookRowVm> Rows { get; set; } = new();
    }
}
