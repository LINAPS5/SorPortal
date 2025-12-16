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
    public class SportNoticeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SportNoticeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // helper: เช็คว่าเป็น admin หรือ dev ไหม (role_id = 6 หรือ 99)
        private bool IsAdminOrDev()
        {
            var roleId = User.FindFirst("role_id")?.Value;
            return roleId == "6" || roleId == "99";
        }

        // GET: SportNotice
        [HttpGet]
        public async Task<IActionResult> Index(int? sportId)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var query = _context.DaySportNotices
                .Include(n => n.Sport)
                .AsQueryable();

            if (sportId.HasValue)
            {
                query = query.Where(n => n.SportId == sportId.Value);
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
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return View(list);
        }

        // GET: SportNotice/Create
        [HttpGet]
        public async Task<IActionResult> Create(int? sportId)
        {
            if (!IsAdminOrDev())
                return Forbid();

            await LoadSportDropdown(sportId);
            var model = new DaySportNotice
            {
                SportId = sportId ?? 0,
                IsActive = true
            };
            return View(model);
        }

        // POST: SportNotice/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DaySportNotice model)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (!ModelState.IsValid)
            {
                await LoadSportDropdown(model.SportId);
                return View(model);
            }

            model.CreatedAt = DateTime.Now;

            _context.DaySportNotices.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "เพิ่มประกาศสำเร็จ";
            return RedirectToAction(nameof(Index), new { sportId = model.SportId });
        }

        // GET: SportNotice/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var notice = await _context.DaySportNotices.FindAsync(id);
            if (notice == null)
                return NotFound();

            await LoadSportDropdown(notice.SportId);
            return View(notice);
        }

        // POST: SportNotice/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DaySportNotice model)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (id != model.NoticeId)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await LoadSportDropdown(model.SportId);
                return View(model);
            }

            try
            {
                _context.DaySportNotices.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "แก้ไขประกาศสำเร็จ";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await NoticeExists(model.NoticeId))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index), new { sportId = model.SportId });
        }

        // GET: SportNotice/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var notice = await _context.DaySportNotices
                .Include(n => n.Sport)
                .FirstOrDefaultAsync(n => n.NoticeId == id);

            if (notice == null)
                return NotFound();

            return View(notice);
        }

        // POST: SportNotice/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var notice = await _context.DaySportNotices.FindAsync(id);
            if (notice == null)
                return NotFound();

            var sportId = notice.SportId;

            _context.DaySportNotices.Remove(notice);
            await _context.SaveChangesAsync();

            TempData["Success"] = "ลบประกาศสำเร็จ";
            return RedirectToAction(nameof(Index), new { sportId });
        }

        // ---------------- helper methods ----------------

        private async Task LoadSportDropdown(int? selectedSportId = null)
        {
            ViewBag.SportOptions = await _context.DaySportNames
                .OrderBy(s => s.Sport_name)
                .Select(s => new SelectListItem
                {
                    Value = s.Sport_id.ToString(),
                    Text = s.Sport_name,
                    Selected = (selectedSportId.HasValue && s.Sport_id == selectedSportId.Value)
                })
                .ToListAsync();
        }

        private async Task<bool> NoticeExists(int id)
        {
            return await _context.DaySportNotices.AnyAsync(e => e.NoticeId == id);
        }
    }
}
