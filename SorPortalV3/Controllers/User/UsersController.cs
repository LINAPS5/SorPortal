using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SorPortalV3.Data;
using SorPortalV3.Models.Data_user;
using SorPortalV3.ViewModels.User;

namespace SorPortalV3.Controllers
{
    [Authorize(Policy = "AdminOrDevOnly")] // อยากให้เฉพาะ admin/dev ใช้ได้ ค่อยเพิ่มเช็คด้านใน
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Users
        public async Task<IActionResult> Index()
        {
            // แสดงทุก user + join ชื่อตำแหน่ง/คณะ/role
            var users = await _context.DataUser
                .Include(u => u.Faculty)
                .Include(u => u.Role)
                .Include(u => u.Position)
                .OrderBy(u => u.Student_id)
                .Select(u => new UserEditViewModel
                {
                    StudentId = u.Student_id,
                    Email = u.Email,
                    FirstName = u.First_name,
                    Surname = u.Surname,
                    FacultyId = u.Faculty_id,
                    RoleId = u.Role_id,
                    PositionId = u.Position_id,
                    FacultyName = u.Faculty != null ? u.Faculty.Faculty_name : null,
                    RoleName = u.Role != null ? u.Role.Role_name : null,
                    PositionName = u.Position != null ? u.Position.Position_name : null
                })
                .ToListAsync();

            return View(users);
        }

        // GET: Users/Create
        public async Task<IActionResult> Create()
        {
            await PrepareDropDowns();
            return View();
        }

        // POST: Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PrepareDropDowns();
                return View(model);
            }

            var user = new DataUser
            {
                Student_id = model.StudentId,
                Email = model.Email,
                First_name = model.FirstName,
                Surname = model.Surname,
                Faculty_id = model.FacultyId,
                Role_id = model.RoleId,
                Position_id = model.PositionId
            };

            _context.DataUser.Add(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "สร้างผู้ใช้สำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // GET: Users/Edit/68015016
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _context.DataUser
                .Include(u => u.Faculty)
                .Include(u => u.Role)
                .Include(u => u.Position)
                .FirstOrDefaultAsync(u => u.Student_id == id);

            if (user == null)
                return NotFound();

            var vm = new UserEditViewModel
            {
                StudentId = user.Student_id,
                Email = user.Email,
                FirstName = user.First_name,
                Surname = user.Surname,
                FacultyId = user.Faculty_id,
                RoleId = user.Role_id,
                PositionId = user.Position_id
            };

            await PrepareDropDowns();
            return View(vm);
        }

        // POST: Users/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PrepareDropDowns();
                return View(model);
            }

            var user = await _context.DataUser
                .FirstOrDefaultAsync(u => u.Student_id == model.StudentId);

            if (user == null)
                return NotFound();

            user.Email = model.Email;
            user.First_name = model.FirstName;
            user.Surname = model.Surname;
            user.Faculty_id = model.FacultyId;
            user.Role_id = model.RoleId;
            user.Position_id = model.PositionId;

            await _context.SaveChangesAsync();

            TempData["Success"] = "แก้ไขข้อมูลผู้ใช้สำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // POST: Users/Delete/68015016
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _context.DataUser
                .FirstOrDefaultAsync(u => u.Student_id == id);

            if (user == null)
            {
                TempData["Error"] = "ไม่พบผู้ใช้ที่ต้องการลบ";
                return RedirectToAction(nameof(Index));
            }

            _context.DataUser.Remove(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "ลบผู้ใช้สำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // เตรียม dropdown สำหรับ Create/Edit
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
