using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SorPortalV3.Data;
using SorPortalV3.Models.DaySport;
using SorPortalV3.ViewModels.Daysport;

namespace SorPortalV3.Controllers.DaySport
{
    [Authorize(Roles = "admin,dev")]
    public class BookOrderAdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<BookOrderAdminController> _logger;

        public BookOrderAdminController(
            ApplicationDbContext db,
            ILogger<BookOrderAdminController> logger)
        {
            _db = db;
            _logger = logger;
        }

        // ----------------------------- INDEX -----------------------------
        // แสดงรายการคำสั่งจองทั้งหมด (admin/dev เท่านั้น)
        public async Task<IActionResult> Index()
        {
            var orders = await _db.DaySportBooks
                .OrderByDescending(o => o.Book_id)
                .ToListAsync();

            // map id -> ค่าอ่านง่าย ส่งไปให้ view ใช้ (เลือกเฉพาะคอลัมน์ที่จำเป็น)
            ViewBag.DateMap = await _db.DaySportDates
                .AsNoTracking()
                .Select(d => new { d.Date_id, d.Date })
                .ToDictionaryAsync(x => x.Date_id, x => x.Date);

            ViewBag.SlotMap = await _db.DaySportTimes
                .AsNoTracking()
                .Select(t => new { t.Time_id, t.Time_show })
                .ToDictionaryAsync(x => x.Time_id, x => x.Time_show);

            ViewBag.SportMap = await _db.DaySportNames
                .AsNoTracking()
                .Select(s => new { s.Sport_id, s.Sport_name })
                .ToDictionaryAsync(x => x.Sport_id, x => x.Sport_name);

            ViewBag.FieldMap = await _db.DaySportField
                .AsNoTracking()
                .Select(f => new { f.Field_id, f.Field_name })
                .ToDictionaryAsync(x => x.Field_id, x => x.Field_name);

            return View(orders);
        }


        // ----------------------------- DETAILS -----------------------------
        public async Task<IActionResult> Details(int id)
        {
            var order = await _db.DaySportBooks
                .FirstOrDefaultAsync(o => o.Book_id == id);

            if (order == null)
                return NotFound();

            return View(order);
        }

        // ---------------------- helper: dropdown สำหรับ Create ----------------------
        private async Task FillCreateDropdownsAsync(BookOrderAdminCreateViewModel vm)
        {
            vm.FieldOptions = await _db.DaySportField
                .OrderBy(f => f.Field_name)
                .Select(f => new SelectListItem
                {
                    Value = f.Field_id.ToString(),
                    Text = f.Field_name
                })
                .ToListAsync();

            vm.DateOptions = await _db.DaySportDates
                .OrderBy(d => d.Date)
                .Select(d => new SelectListItem
                {
                    Value = d.Date_id.ToString(),
                    Text = d.Date_show
                })
                .ToListAsync();

            vm.SlotimeOptions = await _db.DaySportTimes
                .OrderBy(t => t.Time_id)
                .Select(t => new SelectListItem
                {
                    Value = t.Time_id.ToString(),
                    Text = t.Time_show
                })
                .ToListAsync();

            vm.SportOptions = await _db.DaySportNames
                .OrderBy(s => s.Sport_name)
                .Select(s => new SelectListItem
                {
                    Value = s.Sport_id.ToString(),
                    Text = s.Sport_name
                })
                .ToListAsync();
        }

        // ----------------------------- CREATE (GET) -----------------------------
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new BookOrderAdminCreateViewModel
            {
                Status = true,
                StatusOder = 0,
                OrderTimeLocal = DateTime.Now // local time (ให้ admin แก้ได้)
            };

            await FillCreateDropdownsAsync(vm);
            return View(vm);
        }

        // ----------------------------- CREATE (POST) -----------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookOrderAdminCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                // debug ว่าช่องไหนพลาด
                var errors = string.Join(" | ",
                    ModelState
                        .Where(kvp => kvp.Value?.Errors.Count > 0)
                        .Select(kvp => $"{kvp.Key}: {string.Join(",", kvp.Value!.Errors.Select(e => e.ErrorMessage))}")
                );

                _logger.LogWarning("BookOrderAdmin.Create ModelState Invalid -> {Errors}", errors);
                TempData["Debug"] = "ModelState Invalid -> " + errors;

                await FillCreateDropdownsAsync(vm);
                return View(vm);
            }

            // map ViewModel -> Entity
            var entity = new DaySportBook
            {
                Field_id = vm.FieldId!.Value,
                Date_id = vm.DateId!.Value,
                Time_id = vm.SlotimeId!.Value,
                Sport_id = vm.SportId!.Value,

                // สามารถเว้นว่างได้
                Faculty_id = string.IsNullOrWhiteSpace(vm.AffId) ? null : vm.AffId,
                Student_id = string.IsNullOrWhiteSpace(vm.UserId) ? null : vm.UserId,

                
                Show_bookoder = true,
                Status = vm.StatusOder,

                Time_up_date = vm.OrderTimeLocal.HasValue
                    ? DateTime.SpecifyKind(vm.OrderTimeLocal.Value, DateTimeKind.Local).ToUniversalTime()
                    : DateTime.UtcNow,
            };

            _db.DaySportBooks.Add(entity);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"สร้างคำสั่งจอง OrderId={entity.Book_id} สำเร็จแล้ว";
            return RedirectToAction(nameof(Index));
        }

        // ---------------------- helper: dropdown สำหรับ Edit ----------------------
        private async Task FillEditDropdownsAsync(DaySportBook order)
        {
            ViewBag.FieldOptions = await _db.DaySportField
                .OrderBy(f => f.Field_id)
                .Select(f => new SelectListItem
                {
                    Value = f.Field_id.ToString(),
                    Text = f.Field_name,
                    Selected = f.Field_id == order.Field_id
                })
                .ToListAsync();

            ViewBag.DateOptions = await _db.DaySportDates
                .OrderBy(d => d.Date)
                .Select(d => new SelectListItem
                {
                    Value = d.Date_id.ToString(),
                    Text = d.Date_show,
                    Selected = d.Date_id == order.Date_id
                })
                .ToListAsync();

            ViewBag.SlotimeOptions = await _db.DaySportTimes
                .OrderBy(t => t.Time_id)
                .Select(t => new SelectListItem
                {
                    Value = t.Time_id.ToString(),
                    Text = t.Time_show,
                    Selected = t.Time_id == order.Time_id
                })
                .ToListAsync();

            ViewBag.SportOptions = await _db.DaySportNames
                .OrderBy(s => s.Sport_id)
                .Select(s => new SelectListItem
                {
                    Value = s.Sport_id.ToString(),
                    Text = s.Sport_name,
                    Selected = s.Sport_id == order.Sport_id
                })
                .ToListAsync();
        }

        // ----------------------------- EDIT (GET) -----------------------------
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _db.DaySportBooks
                .FirstOrDefaultAsync(o => o.Book_id == id);

            if (order == null)
                return NotFound();

            // ถ้าอยากให้ OrderTime แสดงเป็น local ใน form สามารถแปลงได้
            // แต่ต้องรองรับ nullable
            if (order.Time_up_date.HasValue &&
                order.Time_up_date.Value.Kind == DateTimeKind.Utc)
            {
                order.Time_up_date = order.Time_up_date.Value.ToLocalTime();
            }

            await FillEditDropdownsAsync(order);
            return View(order);
        }

        // ----------------------------- EDIT (POST) -----------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DaySportBook order)
        {
            if (id != order.Book_id)
                return NotFound();

            // ลบ validation ของ field ที่เราไม่ได้ bind จากฟอร์ม (ใช้เฉพาะ *Id)
            ModelState.Remove("field_id");
            ModelState.Remove("sport_id");
            ModelState.Remove("time_id");
            ModelState.Remove("date_id");

            // ถ้ายังมี error อื่น ๆ ให้ debug ดู
            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ",
                    ModelState.Where(kvp => kvp.Value?.Errors.Count > 0)
                              .Select(kvp => $"{kvp.Key}: {string.Join(",", kvp.Value!.Errors.Select(e => e.ErrorMessage))}")
                );

                _logger.LogWarning("BookOrderAdmin.Edit ModelState Invalid -> {Errors}", errors);
                TempData["DebugEdit"] = "ModelState Invalid -> " + errors;

                await FillEditDropdownsAsync(order);
                return View(order);
            }

            // แปลงเวลาที่กรอกใน form (local) -> UTC ก่อนบันทึก
            if (order.Time_up_date.HasValue)
            {
                var v = order.Time_up_date.Value;
                if (v.Kind == DateTimeKind.Unspecified)
                    v = DateTime.SpecifyKind(v, DateTimeKind.Local);
                if (v.Kind == DateTimeKind.Local)
                    v = v.ToUniversalTime();
                order.Time_up_date = v;
            }

            try
            {
                _db.DaySportBooks.Update(order);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _db.DaySportBooks.AnyAsync(o => o.Book_id == id);
                if (!exists) return NotFound();
                throw;
            }

            TempData["SuccessMessage"] = $"บันทึกการแก้ไข OrderId={order.Book_id} สำเร็จแล้ว";
            return RedirectToAction(nameof(Index));
        }



        // ----------------------------- DELETE (GET) -----------------------------
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _db.DaySportBooks
                .FirstOrDefaultAsync(o => o.Book_id == id);

            if (order == null)
                return NotFound();

            return View(order);
        }

        // ----------------------------- DELETE (POST) -----------------------------
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _db.DaySportBooks
                .FirstOrDefaultAsync(o => o.Book_id == id);

            if (order != null)
            {
                _db.DaySportBooks.Remove(order);
                await _db.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = $"ลบ OrderId={id} แล้ว";
            return RedirectToAction(nameof(Index));
        }

        // ----------------------------- Toggle Visible -----------------------------
        [HttpPost]
        public async Task<IActionResult> ToggleVisible(int id)
        {
            var order = await _db.DaySportBooks.FindAsync(id);
            if (order == null) return NotFound();

            order.Show_bookoder = !order.Show_bookoder;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ==========================
        //   helper สำหรับ BulkCreate
        // ==========================
        private async Task FillBulkDropdownsAsync(BookOrderAdminBulkCreateViewModel vm)
        {
            vm.FieldOptions = await _db.DaySportField
                .OrderBy(f => f.Field_name)
                .Select(f => new SelectListItem
                {
                    Value = f.Field_id.ToString(),
                    Text = f.Field_name
                })
                .ToListAsync();

            vm.DateOptions = await _db.DaySportDates
                .OrderBy(d => d.Date_id)
                .Select(d => new SelectListItem
                {
                    Value = d.Date_id.ToString(),
                    Text = d.Date_show
                })
                .ToListAsync();

            vm.SlotimeOptions = await _db.DaySportTimes
                .OrderBy(t => t.Time_id)
                .Select(t => new SelectListItem
                {
                    Value = t.Time_id.ToString(),
                    Text = t.Time_show
                })
                .ToListAsync();

            vm.SportOptions = await _db.DaySportNames
                .OrderBy(s => s.Sport_name)
                .Select(s => new SelectListItem
                {
                    Value = s.Sport_id.ToString(),
                    Text = s.Sport_name
                })
                .ToListAsync();
        }

        // ==========================
        //      BULK CREATE (GET)
        // ==========================
        [HttpGet]
        public async Task<IActionResult> BulkCreate()
        {
            var vm = new BookOrderAdminBulkCreateViewModel();

            // เริ่มต้นให้มี 1 แถว
            vm.Items.Add(new BookOrderAdminBulkItemViewModel
            {
                Status = false,
                StatusOder = 0,
                //OrderTimeLocal = DateTime.Now,
                OderVisible = false
            });

            await FillBulkDropdownsAsync(vm);
            return View(vm);
        }

        // ==========================
        //      BULK CREATE (POST)
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkCreate(BookOrderAdminBulkCreateViewModel vm)
        {
            if (vm.Items == null || vm.Items.Count == 0)
            {
                ModelState.AddModelError("", "กรุณาเพิ่มรายการอย่างน้อย 1 รายการ");
            }

            if (!ModelState.IsValid)
            {
                await FillBulkDropdownsAsync(vm);
                return View(vm);
            }

            var entities = new List<DaySportBook>();

            // กันซ้ำในฟอร์มเองด้วย (เช่น เพิ่มแถวเหมือนกันเป๊ะ 2 แถว)
            var seenKeys = new HashSet<string>();

            int skippedIncomplete = 0;
            int skippedExistingDb = 0;

            foreach (var row in vm.Items)
            {
                // ถ้าแถวใดยังไม่เลือก field/date/slot/sport ให้ข้าม
                if (!row.FieldId.HasValue ||
                    !row.DateId.HasValue ||
                    !row.SlotimeId.HasValue ||
                    !row.SportId.HasValue)
                {
                    skippedIncomplete++;
                    continue;
                }

                // key สำหรับเช็คซ้ำใน batch เดียวกัน
                var key = $"{row.FieldId.Value}-{row.DateId.Value}-{row.SlotimeId.Value}-{row.SportId.Value}";

                if (!seenKeys.Add(key))
                {
                    // แถวนี้ซ้ำกับแถวก่อนหน้าในแบบฟอร์ม → ข้าม
                    skippedExistingDb++; // นับรวมเป็นชนซ้ำ
                    continue;
                }

                // เช็คกับ DB ว่ามี slot นี้อยู่แล้วหรือยัง
                bool exists = await _db.DaySportBooks.AnyAsync(o =>
                    o.Field_id == row.FieldId.Value &&
                    o.Date_id == row.DateId.Value &&
                    o.Time_id == row.SlotimeId.Value &&
                    o.Sport_id == row.SportId.Value
                );

                if (exists)
                {
                    // ถ้ามีอยู่แล้ว ไม่ต้อง INSERT ซ้ำ
                    skippedExistingDb++;
                    continue;
                }

                // แปลงเวลา (ถ้าไม่ได้กรอก จะใช้เวลาปัจจุบัน)
                var orderTimeUtc = row.OrderTimeLocal.HasValue
                    ? DateTime.SpecifyKind(row.OrderTimeLocal.Value, DateTimeKind.Local).ToUniversalTime()
                    : DateTime.UtcNow;

                var entity = new DaySportBook
                {
                    Field_id = row.FieldId.Value,
                    Date_id = row.DateId.Value,
                    Time_id = row.SlotimeId.Value,
                    Sport_id = row.SportId.Value,

                    // สามารถเว้นว่างได้ → ถ้าไม่กรอกให้เป็น null
                    Faculty_id = string.IsNullOrWhiteSpace(row.AffId) ? null : row.AffId,
                    Student_id = string.IsNullOrWhiteSpace(row.UserId) ? null : row.UserId,

                    Status = row.StatusOder,
                    Show_bookoder = row.Status,
                    Time_up_date = null
                };

                entities.Add(entity);
            }

            if (entities.Count == 0)
            {
                ModelState.AddModelError("", "ไม่มีรายการใหม่ที่สามารถบันทึกได้ (อาจซ้ำกับข้อมูลเดิมทั้งหมด หรือข้อมูลไม่ครบ)");
                await FillBulkDropdownsAsync(vm);
                return View(vm);
            }

            _db.DaySportBooks.AddRange(entities);
            await _db.SaveChangesAsync();

            var msg = $"สร้างคำสั่งจองใหม่ {entities.Count} รายการสำเร็จแล้ว";
            if (skippedExistingDb > 0 || skippedIncomplete > 0)
            {
                msg += $" (ข้าม {skippedExistingDb} รายการที่ชนกับข้อมูลเดิม/ซ้ำในแบบฟอร์ม และ {skippedIncomplete} รายการที่ข้อมูลไม่ครบ)";
            }

            TempData["SuccessMessage"] = msg;
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleShowBookoder(int id, bool show)
        {
            var book = await _db.DaySportBooks.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            book.Show_bookoder = show;
            await _db.SaveChangesAsync();

            // จะส่งอะไรก็ได้กลับไป ขอสั้น ๆ
            return Ok(new { success = true, value = book.Show_bookoder });
        }

    }
}