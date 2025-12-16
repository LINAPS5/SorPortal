using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SorPortalV3.Data;
using SorPortalV3.Models.DaySport;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SorPortalV3.Controllers
{
    public class BookingWindowController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingWindowController(ApplicationDbContext context)
        {
            _context = context;
        }

        // helper: เช็ค role_id ว่าเป็น admin หรือ dev หรือไม่
        private bool IsAdminOrDev()
        {
            var roleId = User.FindFirst("role_id")?.Value;
            return roleId == "6" || roleId == "99";
        }

        // GET: BookingWindow
        [HttpGet]
        public async Task<IActionResult> Index(int? sportId)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var query = _context.DaySportBookingWindows
                .Include(w => w.Sport)
                .AsQueryable();

            if (sportId.HasValue)
            {
                query = query.Where(w => w.SportId == sportId.Value);
            }

            // dropdown กีฬา
            ViewBag.SportOptions = await _context.DaySportNames
                .OrderBy(s => s.Sport_name)
                .Select(s => new SelectListItem
                {
                    Value = s.Sport_id.ToString(),
                    Text = s.Sport_name
                })
                .ToListAsync();

            ViewBag.SelectedSportId = sportId;

            var list = await query
                .OrderBy(w => w.SportId)
                .ToListAsync();

            return View(list);
        }

        // GET: BookingWindow/Create
        [HttpGet]
        public async Task<IActionResult> Create(int? sportId)
        {
            if (!IsAdminOrDev())
                return Forbid();

            await LoadSportDropdown(sportId);

            var model = new DaySportBookingWindow
            {
                SportId = sportId ?? 0,
                OpenAt = null,
                CloseAt = null
            };

            return View(model);
        }

        // POST: BookingWindow/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DaySportBookingWindow model)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (!ModelState.IsValid)
            {
                await LoadSportDropdown(model.SportId);
                return View(model);
            }

            // ห้ามซ้ำ sportId (เพราะ sportId เป็น PK)
            var exists = await _context.DaySportBookingWindows
                .AnyAsync(w => w.SportId == model.SportId);

            if (exists)
            {
                ModelState.AddModelError("", "กีฬานี้มีการตั้งช่วงเวลาเปิดจองแล้ว กรุณาใช้เมนูแก้ไข");
                await LoadSportDropdown(model.SportId);
                return View(model);
            }

            _context.DaySportBookingWindows.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "ตั้งช่วงเวลาเปิดจองสำเร็จ";
            return RedirectToAction(nameof(Index), new { sportId = model.SportId });
        }

        // GET: BookingWindow/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var window = await _context.DaySportBookingWindows
                .Include(w => w.Sport)
                .FirstOrDefaultAsync(w => w.SportId == id);

            if (window == null)
                return NotFound();

            await LoadSportDropdown(window.SportId);
            return View(window);
        }

        // POST: BookingWindow/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DaySportBookingWindow model)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (id != model.SportId)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await LoadSportDropdown(model.SportId);
                return View(model);
            }

            try
            {
                _context.DaySportBookingWindows.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "อัปเดตช่วงเวลาเปิดจองสำเร็จ";
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _context.DaySportBookingWindows
                    .AnyAsync(w => w.SportId == model.SportId);

                if (!exists)
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index), new { sportId = model.SportId });
        }

        // GET: BookingWindow/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var window = await _context.DaySportBookingWindows
                .Include(w => w.Sport)
                .FirstOrDefaultAsync(w => w.SportId == id);

            if (window == null)
                return NotFound();

            return View(window);
        }

        // POST: BookingWindow/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var window = await _context.DaySportBookingWindows
                .FindAsync(id);

            if (window == null)
                return NotFound();

            _context.DaySportBookingWindows.Remove(window);
            await _context.SaveChangesAsync();

            TempData["Success"] = "ลบช่วงเวลาเปิดจองสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // ---------- helper ----------

        private async Task LoadSportDropdown(int? selectedSportId = null)
        {
            ViewBag.SportOptions = await _context.DaySportNames
                .OrderBy(s => s.Sport_name)
                .Select(s => new SelectListItem
                {
                    Value = s.Sport_id.ToString(),
                    Text = s.Sport_name,
                    Selected = selectedSportId.HasValue && s.Sport_id == selectedSportId.Value
                })
                .ToListAsync();
        }
    }
}
