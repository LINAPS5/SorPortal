using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SorPortalV3.Data;
using SorPortalV3.Models.DaySport;
using System.Threading.Tasks;

namespace SorPortalV3.Controllers.DaySport
{
    [Authorize] // กันก่อนว่าอย่างน้อยต้อง login
    public class DaySportTimeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DaySportTimeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ใช้ check สิทธิ์ admin / dev (role_id = 6, 99)
        private bool IsAdminOrDev()
        {
            var roleId = User.FindFirst("role_id")?.Value;
            return roleId == "6" || roleId == "99";
        }

        // GET: DaySportTime
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (!IsAdminOrDev())
                return Forbid();

            var list = await _context.DaySportTimes
                .OrderBy(t => t.Time_start)
                .ToListAsync();

            return View(list);
        }

        // GET: DaySportTime/Create
        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdminOrDev())
                return Forbid();

            return View(new DaySportTime());
        }

        // POST: DaySportTime/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DaySportTime model)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.DaySportTimes.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "เพิ่มช่วงเวลาใหม่สำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // GET: DaySportTime/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var time = await _context.DaySportTimes.FindAsync(id);
            if (time == null)
            {
                return NotFound();
            }

            return View(time);
        }

        // POST: DaySportTime/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DaySportTime model)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (id != model.Time_id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                _context.DaySportTimes.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "บันทึกการแก้ไขช่วงเวลาเรียบร้อยแล้ว";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.DaySportTimes.AnyAsync(t => t.Time_id == id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: DaySportTime/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var time = await _context.DaySportTimes
                .FirstOrDefaultAsync(t => t.Time_id == id);

            if (time == null)
            {
                return NotFound();
            }

            return View(time);
        }

        // POST: DaySportTime/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var time = await _context.DaySportTimes.FindAsync(id);
            if (time == null)
            {
                return NotFound();
            }

            _context.DaySportTimes.Remove(time);
            await _context.SaveChangesAsync();

            TempData["Success"] = "ลบช่วงเวลาเรียบร้อยแล้ว";
            return RedirectToAction(nameof(Index));
        }
    }
}
