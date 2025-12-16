using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SorPortalV3.Data;
using SorPortalV3.Models.DaySport;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SorPortalV3.Controllers
{
    public class DaySportDateController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DaySportDateController(ApplicationDbContext context)
        {
            _context = context;
        }

        // helper: เช็คว่าเป็น admin หรือ dev หรือไม่ (role_id = 6, 99)
        private bool IsAdminOrDev()
        {
            var roleId = User.FindFirst("role_id")?.Value;
            return roleId == "6" || roleId == "99";
        }

        // GET: DaySportDate
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (!IsAdminOrDev())
                return Forbid();

            var list = await _context.DaySportDates
                .OrderBy(d => d.Date)
                .ToListAsync();

            return View(list);
        }

        // GET: DaySportDate/Create
        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdminOrDev())
                return Forbid();

            var model = new DaySportDate
            {
                Date = DateTime.Today,
                Date_show = DateTime.Today.ToString("yyyy-MM-dd")
            };
            return View(model);
        }

        // POST: DaySportDate/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DaySportDate model)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // ถ้า Date_show ว่าง ให้ gen จาก Date
            if (string.IsNullOrEmpty(model.Date_show) && model.Date.HasValue)
            {
                model.Date_show = model.Date.Value.ToString("yyyy-MM-dd");
            }

            _context.DaySportDates.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "เพิ่มวันที่สำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // GET: DaySportDate/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var date = await _context.DaySportDates
                .FirstOrDefaultAsync(d => d.Date_id == id);

            if (date == null)
                return NotFound();

            return View(date);
        }

        // POST: DaySportDate/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DaySportDate model)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (id != model.Date_id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // ถ้า Date_show ว่าง ให้ gen จาก Date
            if (string.IsNullOrEmpty(model.Date_show) && model.Date.HasValue)
            {
                model.Date_show = model.Date.Value.ToString("yyyy-MM-dd");
            }

            try
            {
                _context.DaySportDates.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "แก้ไขข้อมูลวันที่สำเร็จ";
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _context.DaySportDates
                    .AnyAsync(d => d.Date_id == model.Date_id);
                if (!exists)
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: DaySportDate/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var date = await _context.DaySportDates
                .FirstOrDefaultAsync(d => d.Date_id == id);

            if (date == null)
                return NotFound();

            return View(date);
        }

        // POST: DaySportDate/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var date = await _context.DaySportDates
                .FirstOrDefaultAsync(d => d.Date_id == id);

            if (date == null)
                return NotFound();

            _context.DaySportDates.Remove(date);
            await _context.SaveChangesAsync();

            TempData["Success"] = "ลบวันที่สำเร็จ";
            return RedirectToAction(nameof(Index));
        }
    }
}
