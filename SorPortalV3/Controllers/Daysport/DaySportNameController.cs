using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SorPortalV3.Data;
using SorPortalV3.Models.DaySport;
using System.Linq;
using System.Threading.Tasks;

namespace SorPortalV3.Controllers
{
    public class DaySportNameController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DaySportNameController(ApplicationDbContext context)
        {
            _context = context;
        }

        // helper: ให้เฉพาะ admin / dev (role_id = 6, 99) ใช้งานได้
        private bool IsAdminOrDev()
        {
            var roleId = User.FindFirst("role_id")?.Value;
            return roleId == "6" || roleId == "99";
        }

        // GET: DaySportName
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (!IsAdminOrDev())
                return Forbid();

            var list = await _context.DaySportNames
                .OrderBy(s => s.Sport_name)
                .ToListAsync();

            return View(list);
        }

        // GET: DaySportName/Create
        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdminOrDev())
                return Forbid();

            return View(new DaySportName());
        }

        // POST: DaySportName/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DaySportName model)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.DaySportNames.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "เพิ่มชนิดกีฬาสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // GET: DaySportName/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var sport = await _context.DaySportNames
                .FirstOrDefaultAsync(s => s.Sport_id == id);

            if (sport == null)
                return NotFound();

            return View(sport);
        }

        // POST: DaySportName/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DaySportName model)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (id != model.Sport_id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                _context.DaySportNames.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "แก้ไขชนิดกีฬาสำเร็จ";
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _context.DaySportNames
                    .AnyAsync(s => s.Sport_id == model.Sport_id);
                if (!exists)
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: DaySportName/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var sport = await _context.DaySportNames
                .FirstOrDefaultAsync(s => s.Sport_id == id);

            if (sport == null)
                return NotFound();

            return View(sport);
        }

        // POST: DaySportName/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var sport = await _context.DaySportNames
                .FirstOrDefaultAsync(s => s.Sport_id == id);

            if (sport == null)
                return NotFound();

            _context.DaySportNames.Remove(sport);
            await _context.SaveChangesAsync();

            TempData["Success"] = "ลบชนิดกีฬาสำเร็จ";
            return RedirectToAction(nameof(Index));
        }
    }
}
