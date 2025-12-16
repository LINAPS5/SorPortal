using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SorPortalV3.Data;
using SorPortalV3.Models.Data_user;

namespace SorPortalV3.Controllers
{
    [Authorize(Policy = "AdminOrDevOnly")] // policy ที่คุณตั้งไว้แล้ว (role_id = 6,99)
    public class AutoSubController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AutoSubController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: AutoSub
        public async Task<IActionResult> Index()
        {
            var list = await _context.DataAutoSubs
                .Include(a => a.Faculty)
                .Include(a => a.Role)
                .Include(a => a.Position)
                .OrderBy(a => a.Email)
                .ToListAsync();

            return View(list);
        }

        // GET: AutoSub/Create
        public async Task<IActionResult> Create()
        {
            await PrepareDropDowns();
            return View(new DataAutoSub());
        }

        // POST: AutoSub/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DataAutoSub model)
        {
            if (!ModelState.IsValid)
            {
                await PrepareDropDowns();
                return View(model);
            }

            _context.DataAutoSubs.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "เพิ่มข้อมูล Auto-Sub สำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // GET: AutoSub/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _context.DataAutoSubs
                .Include(a => a.Faculty)
                .Include(a => a.Role)
                .Include(a => a.Position)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (entity == null)
                return NotFound();

            await PrepareDropDowns();
            return View(entity);
        }

        // POST: AutoSub/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DataAutoSub model)
        {
            if (id != model.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await PrepareDropDowns();
                return View(model);
            }

            var entity = await _context.DataAutoSubs.FirstOrDefaultAsync(a => a.Id == id);
            if (entity == null)
                return NotFound();

            entity.Email = model.Email;
            entity.Role_id = model.Role_id;
            entity.Faculty_id = model.Faculty_id;
            entity.Position_id = model.Position_id;

            await _context.SaveChangesAsync();

            TempData["Success"] = "แก้ไขข้อมูล Auto-Sub สำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // POST: AutoSub/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.DataAutoSubs.FirstOrDefaultAsync(a => a.Id == id);
            if (entity == null)
            {
                TempData["Error"] = "ไม่พบข้อมูลที่ต้องการลบ";
                return RedirectToAction(nameof(Index));
            }

            _context.DataAutoSubs.Remove(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "ลบข้อมูล Auto-Sub สำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // เตรียม dropdown ของ Faculty / Role / Position
        private async Task PrepareDropDowns()
        {
            ViewBag.FacultyOptions = await _context.DataFaculties
                .OrderBy(f => f.Faculty_name)
                .Select(f => new SelectListItem
                {
                    Value = f.Faculty_id,
                    Text = f.Faculty_name
                })
                .ToListAsync();

            ViewBag.RoleOptions = await _context.DataRoles
                .OrderBy(r => r.Role_name)
                .Select(r => new SelectListItem
                {
                    Value = r.Role_id.ToString(),
                    Text = r.Role_name
                })
                .ToListAsync();

            ViewBag.PositionOptions = await _context.DataPositions
                .OrderBy(p => p.Position_name)
                .Select(p => new SelectListItem
                {
                    Value = p.Position_id.ToString(),
                    Text = p.Position_name
                })
                .ToListAsync();
        }
    }
}
