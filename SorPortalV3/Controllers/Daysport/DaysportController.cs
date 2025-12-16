using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SorPortalV3.Data;
using SorPortalV3.Models.Data_user;
using SorPortalV3.Models.DaySport;
using SorPortalV3.ViewModels.Daysport;
using System.Security.Claims;
using SorPortalV3.Models.Log;


namespace SorPortalV3.Controllers.Daysport
{
    public class DaysportController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DaysportController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index(int? sportId, int? fieldId)
        {
            var now = DateTime.Now;
            var delayMinutes = await _context.DaySportConfig
                .OrderBy(c => c.Config_id)
                .Select(c => c.Timedelay ?? 15)   // 15 นาที ตาม config
                .FirstOrDefaultAsync();

            ViewBag.TimeDelayMinutes = delayMinutes;

            // 2) เคลียร์ booking ที่หมดเวลาแล้ว (Status=1 -> 2)
            var expiredBookings = await _context.DaySportBooks
                .Where(b => b.Status == 1
                         && b.Time_up_date.HasValue
                         && b.Time_up_date.Value.AddMinutes(delayMinutes) <= now)
                .ToListAsync();

            if (expiredBookings.Any())
            {
                foreach (var b in expiredBookings)
                {
                    b.Status = 2;          // 2 = หมดเวลา/ถูกตัดสิทธิ์
                                           // จะล้าง Student_id / Faculty_id หรือไม่ แล้วแต่ design
                                           // b.Student_id = null;
                                           // b.Faculty_id = null;
                    b.Show_bookoder = true;
                }

                await _context.SaveChangesAsync();
            }

            bool inBookingWindow = true;
            string? bookingWindowText = null;

            if (sportId.HasValue)
            {
                var window = await _context.DaySportBookingWindows
                    .FirstOrDefaultAsync(w => w.SportId == sportId.Value);

                if (window != null && (window.OpenAt.HasValue || window.CloseAt.HasValue))
                {
                    inBookingWindow = true;

                    if (window.OpenAt.HasValue && now < window.OpenAt.Value)
                        inBookingWindow = false;

                    if (window.CloseAt.HasValue && now > window.CloseAt.Value)
                        inBookingWindow = false;

                    bookingWindowText =
                        $"{(window.OpenAt.HasValue ? window.OpenAt.Value.ToString("dd/MM/yyyy HH:mm") : "-")} - " +
                        $"{(window.CloseAt.HasValue ? window.CloseAt.Value.ToString("dd/MM/yyyy HH:mm") : "-")}";
                }
            }

            // ส่งค่าไปให้ View ใช้
            ViewBag.InBookingWindow = inBookingWindow;
            ViewBag.BookingWindowText = bookingWindowText;

            // ---------- เตรียม dropdown กีฬา ----------
            ViewBag.SportOptions = await _context.DaySportNames
                .OrderBy(s => s.Sport_name)
                .Select(s => new SelectListItem
                {
                    Value = s.Sport_id.ToString(),
                    Text = s.Sport_name
                })
                .ToListAsync();

            // ---------- เตรียม query สนามพื้นฐาน ----------
            var fieldQuery = _context.DaySportField.AsQueryable();

            // ถ้าเลือก sport แล้ว -> filter สนามเฉพาะที่มีใน DaySportBooks ของ sport นั้น
            if (sportId.HasValue)
            {
                var fieldIdsForSport = await _context.DaySportBooks
                    .Where(b => b.Sport_id == sportId.Value)
                    .Select(b => b.Field_id)
                    .Distinct()
                    .ToListAsync();       // ได้ List<int?> ถ้า Field_id เป็น int?

                // ปรับให้เป็น int? -> int? ให้ตรง
                fieldQuery = fieldQuery.Where(f => fieldIdsForSport.Contains(f.Field_id));
            }

            var fieldList = await fieldQuery
                .OrderBy(f => f.Field_name)
                .Select(f => new SelectListItem
                {
                    Value = f.Field_id.ToString(),
                    Text = f.Field_name
                })
                .ToListAsync();

            ViewBag.FieldOptions = fieldList;

            // เก็บค่าที่เลือกไว้ส่งกลับ View
            ViewBag.SelectedSportId = sportId;
            ViewBag.SelectedFieldId = fieldId;

            // ---------- กรณียังไม่เลือกกีฬาเลย ----------
            if (!sportId.HasValue)
            {
                ViewBag.RequireSelection = true;   // ให้ View ขึ้นข้อความ "กรุณาเลือกกีฬาและสนาม"
                return View(new List<ShowdaysportViewModel>());
            }
            // ----- โหลด “ประกาศของกีฬานี้” -----
            DaySportNotice? sportNotice = await _context.DaySportNotices
                .Where(n => n.SportId == sportId.Value && n.IsActive)
                .OrderByDescending(n => n.CreatedAt)   // เอาอันล่าสุด
                .FirstOrDefaultAsync();

            ViewBag.SportNoticeTitle = sportNotice?.Title;
            ViewBag.SportNoticeMessage = sportNotice?.Message;
            // ---------- เลือกกีฬาแล้ว แต่ยังไม่ได้เลือกสนาม ----------
            if (!fieldId.HasValue)
            {
                // ถ้ามีสนามที่เกี่ยวข้อง -> เลือกอันแรกให้อัตโนมัติ
                var firstFieldId = fieldList
                    .Select(f => int.Parse(f.Value))
                    .Cast<int?>()
                    .FirstOrDefault();

                fieldId = firstFieldId;
                ViewBag.SelectedFieldId = fieldId;
            }

            // ถ้าเลือกกีฬาแล้ว แต่ไม่มีสนามที่เกี่ยวข้องเลย
            if (!fieldId.HasValue)
            {
                ViewBag.NoField = true;  // เอาไว้ให้ View ขึ้นข้อความว่า "กีฬานี้ยังไม่มีสนาม"
                return View(new List<ShowdaysportViewModel>());
            }

            // ---------- query หลัก DaySportBooks ----------
            var query = _context.DaySportBooks
                .Include(b => b.Sport)
                .Include(b => b.Field)
                .Include(b => b.Date)
                .Include(b => b.Time)
                .Include(b => b.StatusText)
                .AsQueryable();

            query = query.Where(b => b.Sport_id == sportId.Value &&
                                     b.Field_id == fieldId.Value &&
                                     b.Show_bookoder);

            var model = await query
                .OrderBy(b => b.Date_id)
                .ThenBy(b => b.Time_id)
                .Select(b => new ShowdaysportViewModel
                {
                    BookId = b.Book_id,
                    SportId = b.Sport_id,
                    FieldId = b.Field_id,
                    DateId = b.Date_id,
                    TimeId = b.Time_id,
                    StudentId = b.Student_id,
                    FacultyId = b.Faculty_id,
                    TimeUpDate = b.Time_up_date,
                    ShowBookoder = b.Show_bookoder,
                    Status = b.Status,

                    SportName = b.Sport != null ? b.Sport.Sport_name : null,
                    FieldName = b.Field != null ? b.Field.Field_name : null,
                    DateText = b.Date != null ? b.Date.Date_show : null,
                    TimeText = b.Time != null ? b.Time.Time_show : null,
                    StatusText = b.StatusText != null ? b.StatusText.Status_name : null
                })
                .ToListAsync();

            ViewBag.RequireSelection = false;
            ViewBag.NoField = false;
            var facClaim = User.FindFirst("faculty_id")?.Value;
            if (!string.IsNullOrEmpty(facClaim) && sportId.HasValue)
            {
                var quota = await _context.DaySportQuotas
                    .SingleOrDefaultAsync(q => q.Faculty_id == facClaim
                                            && q.Sport_id == sportId.Value);

                ViewBag.FacultyQuota = quota?.Quota ?? 0;
            }
            else
            {
                ViewBag.FacultyQuota = null;
            }


            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> TablePartial(int sportId, int fieldId)
        {
            var now = DateTime.Now;
            var delayMinutes = await _context.DaySportConfig
                .OrderBy(c => c.Config_id)
                .Select(c => c.Timedelay ?? 15)   // 15 นาที ตาม config
                .FirstOrDefaultAsync();

            ViewBag.TimeDelayMinutes = delayMinutes;


            var expiredBookings = await _context.DaySportBooks
                .Where(b => b.Status == 1
                         && b.Time_up_date.HasValue
                         && b.Time_up_date.Value.AddMinutes(delayMinutes) <= now)
                .ToListAsync();

            if (expiredBookings.Any())
            {
                foreach (var b in expiredBookings)
                {
                    b.Status = 2;
                    b.Show_bookoder = true;
                }
                await _context.SaveChangesAsync();
            }

            // ---------- เช็คช่วงเวลาเปิดจองของกีฬานี้ ----------
            bool inBookingWindow = true;
            string? bookingWindowText = null;

            var window = await _context.DaySportBookingWindows
                .FirstOrDefaultAsync(w => w.SportId == sportId);

            if (window != null && (window.OpenAt.HasValue || window.CloseAt.HasValue))
            {
                inBookingWindow = true;

                if (window.OpenAt.HasValue && now < window.OpenAt.Value)
                    inBookingWindow = false;

                if (window.CloseAt.HasValue && now > window.CloseAt.Value)
                    inBookingWindow = false;

                bookingWindowText =
                    $"{(window.OpenAt.HasValue ? window.OpenAt.Value.ToString("dd/MM/yyyy HH:mm") : "-")} - " +
                    $"{(window.CloseAt.HasValue ? window.CloseAt.Value.ToString("dd/MM/yyyy HH:mm") : "-")}";
            }

            ViewBag.InBookingWindow = inBookingWindow;
            ViewBag.BookingWindowText = bookingWindowText;
            // โหลดข้อมูลเหมือนใน Index แต่อย่างย่อ
            // ใหม่: กรองเฉพาะช่องที่ Show_bookoder = true
            var query = _context.DaySportBooks
                .Include(b => b.Sport)
                .Include(b => b.Field)
                .Include(b => b.Date)
                .Include(b => b.Time)
                .Include(b => b.StatusText)
                .Where(b => b.Sport_id == sportId
                         && b.Field_id == fieldId
                         && b.Show_bookoder);   // 👈 เพิ่มตรงนี้


            var model = await query
                .OrderBy(b => b.Date_id)
                .ThenBy(b => b.Time_id)
                .Select(b => new ShowdaysportViewModel
                {
                    BookId = b.Book_id,
                    SportId = b.Sport_id,
                    FieldId = b.Field_id,
                    DateId = b.Date_id,
                    TimeId = b.Time_id,
                    StudentId = b.Student_id,
                    FacultyId = b.Faculty_id,
                    TimeUpDate = b.Time_up_date,
                    ShowBookoder = b.Show_bookoder,
                    Status = b.Status,

                    SportName = b.Sport != null ? b.Sport.Sport_name : null,
                    FieldName = b.Field != null ? b.Field.Field_name : null,
                    DateText = b.Date != null ? b.Date.Date_show : null,
                    TimeText = b.Time != null ? b.Time.Time_show : null,
                    StatusText = b.StatusText != null ? b.StatusText.Status_name : null
                })
                .ToListAsync();

            // โควต้าคงเหลือของคณะ (เผื่ออยากโชว์/ใช้ logic เดิม)
            var facClaim = User.FindFirst("faculty_id")?.Value;
            if (!string.IsNullOrEmpty(facClaim))
            {
                var quota = await _context.DaySportQuotas
                    .SingleOrDefaultAsync(q => q.Faculty_id == facClaim
                                            && q.Sport_id == sportId);
                ViewBag.FacultyQuota = quota?.Quota ?? 0;
            }

            ViewBag.SelectedSportId = sportId;
            ViewBag.SelectedFieldId = fieldId;

            return PartialView("_BookingTable", model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reserve(int bookId, int? sportId, int? fieldId)
        {
            if (!sportId.HasValue || !fieldId.HasValue)
            {
                TempData["Error"] = "ข้อมูลกีฬา/สนามไม่ถูกต้อง";
                return RedirectToAction("Index", new { sportId, fieldId });
            }

            // 1) หา user ที่ login อยู่ + faculty
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
            {
                TempData["Error"] = "กรุณาเข้าสู่ระบบก่อนทำการจอง";
                return RedirectToAction("Index", new { sportId, fieldId });
            }

            var user = await _context.DataUser
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || string.IsNullOrEmpty(user.Faculty_id))
            {
                TempData["Error"] = "ไม่พบข้อมูลคณะของผู้ใช้งาน";
                return RedirectToAction("Index", new { sportId, fieldId });
            }

            var facultyId = user.Faculty_id;     // string
            var studentId = user.Student_id;     // สมมติ property นี้มีอยู่ใน SorUser

            // 2) หา quota ของคณะนี้สำหรับกีฬานี้
            var quota = await _context.DaySportQuotas
                .SingleOrDefaultAsync(q => q.Faculty_id == facultyId
                                        && q.Sport_id == sportId.Value);

            if (quota == null)
            {
                TempData["Error"] = "คณะของคุณไม่มีโควตาสำหรับกีฬานี้";
                return RedirectToAction("Index", new { sportId, fieldId });
            }

            // quota.Quota = จำนวนสิทธิ์ที่ยังเหลือ
            var remaining = quota.Quota ?? 0;
            if (remaining <= 0)
            {
                TempData["Error"] = "โควต้าการจองของคณะคุณสำหรับกีฬานี้หมดแล้ว";
                return RedirectToAction("Index", new { sportId, fieldId });
            }

            // 3) หา slot ที่จะจอง
            var slot = await _context.DaySportBooks
                .SingleOrDefaultAsync(b => b.Book_id == bookId);

            if (slot == null)
            {
                TempData["Error"] = "ไม่พบข้อมูลช่วงเวลาที่เลือก";
                return RedirectToAction("Index", new { sportId, fieldId });
            }

            // ถ้า slot ไม่ว่างแล้ว
            if (slot.Status.HasValue && slot.Status != 0)
            {
                TempData["Error"] = "ช่วงเวลานี้ถูกจองแล้ว";
                return RedirectToAction("Index", new { sportId, fieldId });
            }

            // 4) ผ่านทุกเงื่อนไข → ทำการจอง
            var now = DateTime.Now;

            slot.Sport_id = sportId.Value;
            slot.Field_id = fieldId.Value;
            slot.Student_id = studentId;
            slot.Faculty_id = facultyId;
            slot.Time_up_date = now;
            slot.Status = 1;              // 1 = จองแล้ว
            slot.Show_bookoder = true;

            // 5) หัก quota ลง 1
            quota.Quota = remaining - 1;

            // ====== เพิ่ม Log ตรงนี้ ======
            var log = new Logbooking
            {
                Book_id = slot.Book_id,
                Student_id = user.Student_id,
                Timestamp = DateTime.Now,   // ให้ตรงกับชนิด column (ส่วนใหญ่ใช้ Local)
                Log_message = $"RESERVE: student {user.Student_id} faculty {user.Faculty_id} " +
                              $"booked sport {slot.Sport_id} field {slot.Field_id} " +
                              $"date {slot.Date_id} time {slot.Time_id}"
            };

            _context.Logbookings.Add(log);

            await _context.SaveChangesAsync();

            TempData["Success"] = "จองสำเร็จ (คงเหลือโควต้ากีฬา นี้อีก " + quota.Quota + " ครั้ง)";

            return RedirectToAction("Index", new { sportId, fieldId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int bookId, int? sportId, int? fieldId)
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var roleClaim = User.FindFirst("role_id")?.Value;   // ชื่อ claim ให้ตรงกับตอน Add

            if (string.IsNullOrEmpty(email))
            {
                TempData["Error"] = "กรุณาเข้าสู่ระบบก่อนยกเลิกการจอง";
                return RedirectToAction("Index", new { sportId, fieldId });
            }

            // ดึงข้อมูล user ปัจจุบันจากตาราง
            var user = await _context.DataUser
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                TempData["Error"] = "ไม่พบข้อมูลผู้ใช้งาน";
                return RedirectToAction("Index", new { sportId, fieldId });
            }

            // ----------------------------
            // แก้ CS0019: ใช้ string ทั้งคู่
            // ----------------------------
            // ถ้า Role_id เป็น int? ให้ใช้ ?.ToString()
            string roleFromUser = user.Role_id?.ToString();
            string roleId = roleClaim ?? roleFromUser;

            bool isAdmin = roleId == "6";
            bool isDev = roleId == "99";

            var facultyId = user.Faculty_id;
            var studentId = user.Student_id;

            var slot = await _context.DaySportBooks
                .SingleOrDefaultAsync(b => b.Book_id == bookId);

            if (slot == null)
            {
                TempData["Error"] = "ไม่พบข้อมูลช่วงเวลาที่เลือก";
                return RedirectToAction("Index", new { sportId, fieldId });
            }

            // เป็นเจ้าของช่องหรือไม่
            bool isOwner =
                !string.IsNullOrEmpty(facultyId) &&
                !string.IsNullOrEmpty(studentId) &&
                slot.Student_id == studentId &&
                slot.Faculty_id == facultyId;

            // อนุญาต: เจ้าของ หรือ admin หรือ dev
            if (!(isOwner || isAdmin || isDev))
            {
                TempData["Error"] = "คุณไม่มีสิทธิ์ยกเลิกการจองช่องนี้";
                return RedirectToAction("Index", new { sportId, fieldId });
            }

            // ----------------------------
            // คืน quota ให้คณะเจ้าของ booking
            // แก้ CS0266: Sport_id เป็น int? → ใช้ Value หรือ GetValueOrDefault
            // ----------------------------
            string ownerFacultyId = slot.Faculty_id;
            int ownerSportId = slot.Sport_id.HasValue
                ? slot.Sport_id.Value          // int
                : 0;                           // ถ้าไม่มีค่า กำหนดเป็น 0 / ข้ามการคืนโควตา

            if (!string.IsNullOrEmpty(ownerFacultyId) && ownerSportId != 0)
            {
                var quota = await _context.DaySportQuotas
                    .SingleOrDefaultAsync(q => q.Faculty_id == ownerFacultyId
                                            && q.Sport_id == ownerSportId);

                if (quota != null)
                {
                    quota.Quota = (quota.Quota ?? 0) + 1;   // int -> ใส่ใน int? ได้
                }
            }

            // reset ช่องจองให้ว่าง
            slot.Student_id = null;
            slot.Faculty_id = null;
            slot.Time_up_date = null;
            slot.Status = 0;       // หรือ Book_status = 0 ตาม model ของคุณ
            slot.Show_bookoder = true;

            // ====== เพิ่ม Log ตรงนี้ ======
            var log = new Logbooking
            {
                Book_id = slot.Book_id,
                Student_id = user.Student_id,   // หรือใช้ slot.Student_id เดิมที่เก็บไว้ก่อน reset ก็ได้ ถ้าต้องการ
                Timestamp = DateTime.Now,
                Log_message = $"CANCEL: student {user.Student_id} canceled book {slot.Book_id} " +
                              $"(sport {slot.Sport_id}, field {slot.Field_id}, date {slot.Date_id}, time {slot.Time_id})"
            };

            _context.Logbookings.Add(log);

            await _context.SaveChangesAsync();

            TempData["Success"] = "ยกเลิกการจองสำเร็จ";

            return RedirectToAction("Index", new { sportId, fieldId });
        }

    }
}
