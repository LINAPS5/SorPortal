using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SorPortalV3.Data;
using SorPortalV3.Models.DaySport;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SorPortalV3.Controllers
{
    public class DaySportQuotaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DaySportQuotaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // อนุญาตเฉพาะ admin / dev (role_id = 6, 99)
        private bool IsAdminOrDev()
        {
            var roleId = User.FindFirst("role_id")?.Value;
            return roleId == "6" || roleId == "99";
        }

        // GET: DaySportQuota
        [HttpGet]
        public async Task<IActionResult> Index(int? sportId)
        {
            if (!IsAdminOrDev())
                return Forbid();

            // --- เตรียม dropdown กีฬา สำหรับ filter ---
            var sportFilterList = await _context.DaySportNames
                .OrderBy(s => s.Sport_name)
                .Select(s => new SelectListItem
                {
                    Value = s.Sport_id.ToString(),
                    Text = s.Sport_name,
                    Selected = sportId.HasValue && s.Sport_id == sportId.Value
                })
                .ToListAsync();

            ViewBag.SportFilterList = sportFilterList;
            ViewBag.SelectedSportId = sportId;

            // --- query หลักโควต้า ---
            var query = _context.DaySportQuotas
                .Include(q => q.Faculty)
                .Include(q => q.Sport)
                .AsQueryable();

            // ถ้าเลือกกีฬาแล้ว -> filter ตามกีฬา
            if (sportId.HasValue)
            {
                query = query.Where(q => q.Sport_id == sportId.Value);
            }

            var list = await query
                .OrderBy(q => q.Faculty_id)
                .ThenBy(q => q.Sport_id)
                .ToListAsync();

            return View(list);
        }


        // GET: DaySportQuota/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            if (!IsAdminOrDev())
                return Forbid();

            await LoadDropdownsAsync();
            return View(new DaySportQuota());
        }

        // POST: DaySportQuota/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DaySportQuota model)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(model);
            }

            // กันไม่ให้ซ้ำ (Faculty + Sport)
            var exists = await _context.DaySportQuotas
                .AnyAsync(q => q.Faculty_id == model.Faculty_id
                            && q.Sport_id == model.Sport_id);
            if (exists)
            {
                ModelState.AddModelError("", "มีโควตาของคณะนี้สำหรับกีฬานี้อยู่แล้ว");
                await LoadDropdownsAsync();
                return View(model);
            }

            _context.DaySportQuotas.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "เพิ่มโควต้าสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // GET: DaySportQuota/Edit?facultyId=XXX&sportId=1
        [HttpGet]
        public async Task<IActionResult> Edit(string facultyId, int sportId)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (string.IsNullOrEmpty(facultyId))
                return BadRequest();

            var quota = await _context.DaySportQuotas
                .Include(q => q.Faculty)
                .Include(q => q.Sport)
                .FirstOrDefaultAsync(q => q.Faculty_id == facultyId
                                       && q.Sport_id == sportId);

            if (quota == null)
                return NotFound();

            // แก้ไข quota อย่างเดียว ไม่ให้แก้ faculty/sport (เป็น PK)
            return View(quota);
        }

        // POST: DaySportQuota/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(DaySportQuota model)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (!ModelState.IsValid)
            {
                // ถ้า validation ไม่ผ่าน ให้กลับไปหน้าเดิม
                return View(model);
            }

            // หาเรคอร์ดจริงจาก key ใน model
            var quota = await _context.DaySportQuotas
                .FirstOrDefaultAsync(q => q.Faculty_id == model.Faculty_id
                                       && q.Sport_id == model.Sport_id);

            if (quota == null)
                return NotFound();   // กรณี key ไม่ตรงจริง ๆ

            // อัปเดตเฉพาะ Quota
            quota.Quota = model.Quota;

            await _context.SaveChangesAsync();
            TempData["Success"] = "แก้ไขโควต้าสำเร็จ";

            // กลับไปหน้า Index โดย filter ตามกีฬาเดิม
            return RedirectToAction(nameof(Index), new { sportId = model.Sport_id });
        }


        // GET: DaySportQuota/Delete?facultyId=XXX&sportId=1
        [HttpGet]
        public async Task<IActionResult> Delete(string facultyId, int sportId)
        {
            if (!IsAdminOrDev())
                return Forbid();

            if (string.IsNullOrEmpty(facultyId))
                return BadRequest();

            var quota = await _context.DaySportQuotas
                .Include(q => q.Faculty)
                .Include(q => q.Sport)
                .FirstOrDefaultAsync(q => q.Faculty_id == facultyId
                                       && q.Sport_id == sportId);

            if (quota == null)
                return NotFound();

            return View(quota);
        }

        // POST: DaySportQuota/DeleteConfirmed
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string facultyId, int sportId)
        {
            if (!IsAdminOrDev())
                return Forbid();

            var quota = await _context.DaySportQuotas
                .FirstOrDefaultAsync(q => q.Faculty_id == facultyId
                                       && q.Sport_id == sportId);

            if (quota == null)
                return NotFound();

            _context.DaySportQuotas.Remove(quota);
            await _context.SaveChangesAsync();

            TempData["Success"] = "ลบโควต้าสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        // โหลด dropdown คณะ + กีฬา ใช้ใน Create
        private async Task LoadDropdownsAsync()
        {
            ViewBag.FacultyList = await _context.DataFaculties
                .OrderBy(f => f.Faculty_name)
                .Select(f => new SelectListItem
                {
                    Value = f.Faculty_id,
                    Text = f.Faculty_name
                })
                .ToListAsync();

            ViewBag.SportList = await _context.DaySportNames
                .OrderBy(s => s.Sport_name)
                .Select(s => new SelectListItem
                {
                    Value = s.Sport_id.ToString(),
                    Text = s.Sport_name
                })
                .ToListAsync();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SyncAll(int? sportId)
        {
            if (!IsAdminOrDev())
                return Forbid();

            // ดึงคณะทั้งหมด
            var faculties = await _context.DataFaculties
                .Select(f => f.Faculty_id)
                .ToListAsync();

            // ดึงกีฬาตามเงื่อนไข filter
            var sportsQuery = _context.DaySportNames.AsQueryable();
            if (sportId.HasValue)
            {
                sportsQuery = sportsQuery.Where(s => s.Sport_id == sportId.Value);
            }

            var sports = await sportsQuery
                .Select(s => s.Sport_id)
                .ToListAsync();

            // ดึง pair ที่มีอยู่แล้ว
            var existingPairs = await _context.DaySportQuotas
                .Select(q => new { q.Faculty_id, q.Sport_id })
                .ToListAsync();

            var existingSet = new HashSet<(string, int)>(
                existingPairs.Select(x => (x.Faculty_id, x.Sport_id))
            );

            var newQuotas = new List<DaySportQuota>();

            foreach (var fac in faculties)
            {
                foreach (var sport in sports)
                {
                    var key = (fac, sport);
                    if (existingSet.Contains(key))
                        continue;

                    newQuotas.Add(new DaySportQuota
                    {
                        Faculty_id = fac,
                        Sport_id = sport,
                        Quota = 0   // ค่าเริ่มต้น
                    });
                }
            }

            if (newQuotas.Any())
            {
                _context.DaySportQuotas.AddRange(newQuotas);
                await _context.SaveChangesAsync();

                if (sportId.HasValue)
                    TempData["Success"] = $"ซิงค์โควต้าสำหรับกีฬาที่เลือก สร้างใหม่ {newQuotas.Count} รายการ";
                else
                    TempData["Success"] = $"ซิงค์โควต้าทุกกีฬา สร้างใหม่ {newQuotas.Count} รายการ";
            }
            else
            {
                TempData["Success"] = "ข้อมูลโควต้าครบถ้วนแล้ว ไม่มีรายการใหม่ให้สร้าง";
            }

            // redirect กลับไปหน้า Index พร้อม sportId เดิม
            return RedirectToAction(nameof(Index), new { sportId });
        }


    }
}
