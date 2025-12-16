using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SorPortalV3.Data;
using SorPortalV3.Models.DaySport;
using System.Linq;
using System.Threading.Tasks;

namespace SorPortalV3.Controllers
{
    public class DaySportFieldController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DaySportFieldController(ApplicationDbContext context)
        {
            _context = context;
        }

        // helper: ให้เฉพาะ admin/dev (role_id = 6, 99) ใช้ได้
        private bool IsAdminOrDev()
        {
            var roleId = User.FindFirst("role_id")?.Value;
            return roleId == "6" || roleId == "99";
        }

        // GET: DaySportField
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (!IsAdminOrDev())
                return Forbid();

            var list = await _context.DaySportField
                .OrderBy(f => f.Field_name)
                .ToListAsync();

            return View(list);
        }

        // GET: DaySportField/Create
        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdminOrDev())
                return Forbid();

            return View(new DaySportField());
        }

        // POST: DaySportField/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DaySportField model)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.DaySportField.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "เพิ่มสนามสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // GET: DaySportField/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var field = await _context.DaySportField
                .FirstOrDefaultAsync(f => f.Field_id == id);

            if (field == null)
                return NotFound();

            return View(field);
        }

        // POST: DaySportField/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DaySportField model)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (id != model.Field_id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                _context.DaySportField.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "แก้ไขข้อมูลสนามสำเร็จ";
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _context.DaySportField
                    .AnyAsync(f => f.Field_id == model.Field_id);
                if (!exists)
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: DaySportField/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var field = await _context.DaySportField
                .FirstOrDefaultAsync(f => f.Field_id == id);

            if (field == null)
                return NotFound();

            return View(field);
        }

        // POST: DaySportField/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var field = await _context.DaySportField
                .FirstOrDefaultAsync(f => f.Field_id == id);

            if (field == null)
                return NotFound();

            _context.DaySportField.Remove(field);
            await _context.SaveChangesAsync();

            TempData["Success"] = "ลบสนามสำเร็จ";
            return RedirectToAction(nameof(Index));
        }
    }
}
