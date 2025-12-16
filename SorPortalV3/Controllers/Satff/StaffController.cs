using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SorPortalV3.Data;
using SorPortalV3.Models.StaffVm;

namespace SorPortalV3.Controllers.Staff
{
    public class StaffController : Controller
    {
        private readonly ApplicationDbContext _context;
        public StaffController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(int? sportId, int? dateId, int? status, int page = 1, int pageSize = 20)
        {
            var vm = new DayStaffBookIndexVm
            {
                FilterSportId = sportId,
                FilterDateId = dateId,
                FilterStatus = status,
                Page = page < 1 ? 1 : page,
                PageSize = pageSize <= 0 ? 20 : pageSize
            };

            vm.SportOptions = await _context.DaySportNames
                .OrderBy(x => x.Sport_name)
                .Select(x => new SelectListItem { Value = x.Sport_id.ToString(), Text = x.Sport_name ?? "-" })
                .ToListAsync();

            vm.DateOptions = await _context.DaySportDates
                .OrderByDescending(x => x.Date_id)
                .Select(x => new SelectListItem { Value = x.Date_id.ToString(), Text = x.Date_show ?? "-" })
                .ToListAsync();

            vm.StatusOptions = await _context.DayStaffStatuses
                .OrderBy(x => x.Id)
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.StatusName ?? "-" })
                .ToListAsync();

            var q = _context.DayStaffBooks
                .AsNoTracking()
                .Include(x => x.StaffStautsShow)
                .Include(x => x.Owner1)
                .Include(x => x.Owner2)
                .Include(x => x.Book)!.ThenInclude(b => b.Sport)
                .Include(x => x.Book)!.ThenInclude(b => b.Field)
                .Include(x => x.Book)!.ThenInclude(b => b.Date)
                .Include(x => x.Book)!.ThenInclude(b => b.Time)
                .Include(x => x.Book)!.ThenInclude(b => b.StudentId)
                .AsQueryable();

            if (sportId.HasValue)
                q = q.Where(x => x.Book != null && x.Book.Sport_id == sportId.Value);

            if (dateId.HasValue)
                q = q.Where(x => x.Book != null && x.Book.Date_id == dateId.Value);

            if (status.HasValue)
                q = q.Where(x => x.Status == status.Value);

            vm.TotalCount = await q.CountAsync();

            var items = await q
                .OrderBy(x => x.BookId)      // เรียงตาม book_id
                .ThenBy(x => x.Id)           // กันค่าซ้ำแล้วสลับ
                .Skip((vm.Page - 1) * vm.PageSize)
                .Take(vm.PageSize)
                .ToListAsync();


            vm.Rows = items.Select(x => new DayStaffBookRowVm
            {
                Id = x.Id,
                BookId = x.BookId,

                SportName = x.Book?.Sport?.Sport_name,
                FieldName = x.Book?.Field?.Field_name,
                DateShow = x.Book?.Date?.Date_show,
                TimeShow = x.Book?.Time?.Time_show,

                BookerStudentId = x.Book?.Student_id,
                BookerName = ((x.Book?.StudentId?.First_name ?? "") + " " + (x.Book?.StudentId?.Surname ?? "")).Trim(),

                Status = x.Status,
                StatusName = x.StaffStautsShow?.StatusName,

                ShowBook = x.ShowBook,
                Id1Ck = x.Id1Ck,
                Id2Ck = x.Id2Ck,
                Id1Datetime = x.Id1Datetime,
                Id2Datetime = x.Id2Datetime,

                Staff1 = ((x.Owner1?.First_name ?? "") + " " + (x.Owner1?.Surname ?? "")).Trim(),
                Staff2 = ((x.Owner2?.First_name ?? "") + " " + (x.Owner2?.Surname ?? "")).Trim(),
            }).ToList();

            return View(vm);
        }
    }
}

