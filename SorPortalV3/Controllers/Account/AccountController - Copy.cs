//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Authentication.Google;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using SorPortalV3.Data;
//using SorPortalV3.Models.Data_user;
//using SorPortalV3.Models.Log;
//using SorPortalV3.ViewModel.Account;
//using System.Security.Claims;
//namespace SorPortalV3.Controllers.Account
//{
//    public class AccountController : Controller
//    {
//        private readonly ApplicationDbContext _context;
//        public AccountController(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        // หน้า Login (แสดง UI)
//        [HttpGet]
//        [AllowAnonymous]   // เผื่อคุณใช้ [Authorize] global
//        public IActionResult Login(string? returnUrl = "/")
//        {
//            // ✅ ถ้าล็อกอินแล้ว ให้เด้งไป Home/Index ทันที
//            if (User.Identity?.IsAuthenticated == true)
//            {
//                return RedirectToAction("Index", "Home");
//            }

//            ViewData["ReturnUrl"] = returnUrl;
//            return View();  // ไปหา Views/Account/Login.cshtml
//        }


//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        [AllowAnonymous]
//        public IActionResult LoginWithGoogle(string? returnUrl = "/")
//        {
//            returnUrl ??= Url.Action("Index", "Home");
//            var properties = new AuthenticationProperties
//            {
//                RedirectUri = Url.Action(nameof(GoogleResponse), new { returnUrl })
//            };

//            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
//        }

//        [HttpGet]
//        public async Task<IActionResult> GoogleResponse(string? returnUrl = "/")
//        {
//            returnUrl ??= Url.Action("Index", "Home");

//            // 1) ดึงข้อมูลจาก Google
//            var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
//            if (!result.Succeeded)
//            {
//                return RedirectToAction("Index", "Home");
//            }

//            var principal = result.Principal;
//            var email = principal.FindFirst(ClaimTypes.Email)?.Value;
//            var name = principal.FindFirst(ClaimTypes.Name)?.Value;
//            var givenName = principal.FindFirst(ClaimTypes.GivenName)?.Value;
//            var familyName = principal.FindFirst(ClaimTypes.Surname)?.Value;

//            if (string.IsNullOrEmpty(email))
//            {
//                return RedirectToAction("Index", "Home");
//            }

//            // 2) ตรวจว่าเป็นเมลที่อนุญาต
//            var isKmitlMail = email.EndsWith("@kmitl.ac.th", StringComparison.OrdinalIgnoreCase);
//            var isSpecial = email.Equals("linapsmsi@gmail.com", StringComparison.OrdinalIgnoreCase);

//            if (!isKmitlMail && !isSpecial)
//            {
//                TempData["LoginError"] = "กรุณาใช้เมลสถาบัน (@kmitl.ac.th)";
//                return RedirectToAction("Login");
//            }

//            // 3) config autosub จาก data_user_autosub (ถ้ามี)
//            var autosub = await _context.DataAutoSubs
//                .FirstOrDefaultAsync(a => a.Email == email);

//            // 4) หา user เดิมจาก data_user
//            var user = await _context.DataUser
//                .Include(u => u.Role)
//                .Include(u => u.Faculty)
//                .Include(u => u.Position)
//                .FirstOrDefaultAsync(u => u.Email == email);

//            // 4.1 ถ้ามี user อยู่แล้ว + มี autosub → sync role/faculty/position
//            if (user != null && autosub != null)
//            {
//                // เตรียม facultyId จาก autosub แล้วเช็คว่ามีใน data_faculty จริง
//                var facultyId = autosub.Faculty_id;

//                if (!string.IsNullOrEmpty(facultyId))
//                {
//                    var facExists = await _context.DataFaculties
//                        .AnyAsync(f => f.Faculty_id == facultyId);

//                    if (!facExists)
//                    {
//                        // ถ้าไม่เจอ ให้ใช้ค่าเดิมของ user แทน กัน FK เด้ง
//                        facultyId = user.Faculty_id;
//                    }
//                }

//                user.Role_id = autosub.Role_id;
//                user.Faculty_id = facultyId;
//                user.Position_id = autosub.Position_id;

//                await _context.SaveChangesAsync();

//                // reload อีกรอบให้ navigation อัปเดต
//                user = await _context.DataUser
//                    .Include(u => u.Role)
//                    .Include(u => u.Faculty)
//                    .Include(u => u.Position)
//                    .FirstAsync(u => u.Email == email);
//            }

//            // 4.2 ถ้ายังไม่มี user ให้สร้างใหม่
//            // 2) ถ้ายังไม่มีให้สร้างใหม่ใน data_user
//            if (user == null)
//            {
//                // เลือกค่า default จากตารางอ้างอิง
//                var defaultRole = await _context.DataRoles
//                    .FirstOrDefaultAsync(r => r.Role_id == 1);
//                var defaultPosition = await _context.DataPositions
//                    .FirstOrDefaultAsync(p => p.Position_id == 0);
//                var defaultFaculty = await _context.DataFaculties
//                    .FirstOrDefaultAsync(f => f.Faculty_id == "NON");

//                var studentId = email.Split('@')[0];

//                // ถ้ามี autosub → ใช้ autosub ก่อน fallback เป็น default
//                var roleId = autosub?.Role_id ?? defaultRole?.Role_id;
//                var positionId = autosub?.Position_id ?? defaultPosition?.Position_id;
//                var facultyId = autosub?.Faculty_id ?? defaultFaculty?.Faculty_id;

//                // กันเคส facultyId ไม่มีใน data_faculty → ใช้ NON แทน
//                if (!string.IsNullOrEmpty(facultyId))
//                {
//                    var facExists = await _context.DataFaculties
//                        .AnyAsync(f => f.Faculty_id == facultyId);

//                    if (!facExists)
//                    {
//                        facultyId = defaultFaculty?.Faculty_id;
//                    }
//                }

//                user = new DataUser
//                {
//                    Student_id = studentId,
//                    Email = email,
//                    First_name = givenName ?? name ?? email,
//                    Surname = familyName ?? "",
//                    Role_id = roleId,        // ✅ ใช้ค่าที่คำนวณแล้ว
//                    Position_id = positionId,    // ✅
//                    Faculty_id = facultyId      // ✅
//                };

//                // เคสเมลพิเศษ → override role/position
//                if (email.Equals("linapsmsi@gmail.com", StringComparison.OrdinalIgnoreCase))
//                {
//                    user.Role_id = 99;
//                    user.Position_id = 99;
//                    // Faculty_id ยังใช้ facultyId ที่ validate แล้ว
//                }

//                _context.DataUser.Add(user);
//                await _context.SaveChangesAsync();

//                // reload อีกรอบพร้อม navigation
//                user = await _context.DataUser
//                    .Include(u => u.Role)
//                    .Include(u => u.Faculty)
//                    .Include(u => u.Position)
//                    .FirstAsync(u => u.Email == email);
//            }

//            // 5) สร้าง Claims จาก data_user
//            var displayName = $"{user.First_name} {user.Surname}".Trim();

//            var claims = new List<Claim>
//    {
//        new Claim(ClaimTypes.NameIdentifier, user.Student_id ?? email),
//        new Claim(ClaimTypes.Name, string.IsNullOrEmpty(displayName) ? email : displayName),
//        new Claim(ClaimTypes.Email, user.Email ?? email),
//    };

//            if (user.Role != null && !string.IsNullOrEmpty(user.Role.Role_name))
//            {
//                claims.Add(new Claim(ClaimTypes.Role, user.Role.Role_name));
//                claims.Add(new Claim("role_id", user.Role.Role_id.ToString()));
//                claims.Add(new Claim("role_name", user.Role.Role_name ?? ""));
//            }

//            if (!string.IsNullOrEmpty(user.Faculty_id))
//                claims.Add(new Claim("faculty_id", user.Faculty_id));

//            if (user.Faculty != null && !string.IsNullOrEmpty(user.Faculty.Faculty_name))
//                claims.Add(new Claim("faculty", user.Faculty.Faculty_name));

//            if (user.Position_id.HasValue)
//                claims.Add(new Claim("position_id", user.Position_id.Value.ToString()));

//            if (user.Position != null && !string.IsNullOrEmpty(user.Position.Position_name))
//                claims.Add(new Claim("position", user.Position.Position_name));

//            // 6) สร้าง cookie login
//            var claimsIdentity = new ClaimsIdentity(
//                claims,
//                CookieAuthenticationDefaults.AuthenticationScheme);

//            var authProps = new AuthenticationProperties
//            {
//                IsPersistent = true,
//                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
//            };

//            await HttpContext.SignInAsync(
//                CookieAuthenticationDefaults.AuthenticationScheme,
//                new ClaimsPrincipal(claimsIdentity),
//                authProps);

//            // 7) log การ Login
//            var log = new Loguser
//            {
//                Student_id = user.Student_id,
//                Emails = user.Email,
//                Timestamp = DateTime.Now,  // column ใช้ timestamp without time zone แล้ว
//                Log_message = "Login"
//            };

//            _context.Logusers.Add(log);
//            await _context.SaveChangesAsync();

//            // 8) ถ้ายังเป็น NON ให้ไปเลือกคณะก่อน
//            if (user.Faculty_id == "NON")
//            {
//                return RedirectToAction("SelectFaculty", "Account", new { returnUrl });
//            }

//            // 9) ถ้าปกติ → กลับหน้า Home
//            return RedirectToAction("Index", "Home");
//        }


//        // Logout
//        [HttpPost]
//        public async Task<IActionResult> Logout()
//        {
//            // ดึงข้อมูลจาก Claims ก่อน sign-out
//            var email = User.FindFirst(ClaimTypes.Email)?.Value;
//            var studentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

//            if (!string.IsNullOrEmpty(email))
//            {
//                var log = new Loguser
//                {
//                    Student_id = studentId,
//                    Emails = email,
//                    Timestamp = DateTime.Now,
//                    Log_message = "LOGOUT"
//                };

//                _context.Logusers.Add(log);
//                await _context.SaveChangesAsync();
//            }
//            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
//            return RedirectToAction("Index", "Home");
//        }

//        [Authorize]// หน้าเลือกคณะ (เข้าได้เฉพาะคนที่ login แล้ว)
//        [HttpGet]
//        public async Task<IActionResult> SelectFaculty(string? returnUrl = "/")
//        {
//            // ดึง list คณะจาก data_user_faculty (ยกเว้น NON)
//            var faculties = await _context.DataFaculties
//                .Where(f => f.Faculty_id != "NON")
//                .OrderBy(f => f.Faculty_name)
//                .ToListAsync();

//            var vm = new SelectFacultyViewModel
//            {
//                ReturnUrl = returnUrl,
//                Faculties = faculties.Select(f => new SelectListItem
//                {
//                    Value = f.Faculty_id,
//                    Text = f.Faculty_name
//                }).ToList()
//            };

//            return View(vm);  // ไปหา Views/Account/SelectFaculty.cshtml
//        }
//        // ส่งฟอร์มเลือกคณะกลับมา
//        [Authorize]
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> SelectFaculty(SelectFacultyViewModel model)
//        {
//            if (!ModelState.IsValid)
//            {
//                // ถ้า validate ไม่ผ่าน (ไม่ได้เลือกคณะ) → โหลด list คณะให้ใหม่แล้วโชว์หน้าเดิม
//                var faculties = await _context.DataFaculties
//                    .Where(f => f.Faculty_id != "NON")
//                    .OrderBy(f => f.Faculty_name)
//                    .ToListAsync();

//                model.Faculties = faculties.Select(f => new SelectListItem
//                {
//                    Value = f.Faculty_id,
//                    Text = f.Faculty_name
//                }).ToList();

//                return View(model);
//            }

//            // หาผู้ใช้จาก email ที่อยู่ใน Claims ปัจจุบัน
//            var email = User.FindFirst(ClaimTypes.Email)?.Value;
//            if (string.IsNullOrEmpty(email))
//            {
//                // กรณีหา email ไม่เจอ ให้ส่งกลับ login
//                return RedirectToAction("Login");
//            }

//            var user = await _context.DataUser
//                .Include(u => u.Role)
//                .Include(u => u.Faculty)
//                .Include(u => u.Position)
//                .FirstOrDefaultAsync(u => u.Email == email);

//            if (user == null)
//            {
//                // หา user ไม่เจอ (ไม่น่าจะเกิด) กลับ login
//                return RedirectToAction("Login");
//            }

//            // อัปเดต faculty ของ user
//            user.Faculty_id = model.FacultyId;
//            await _context.SaveChangesAsync();

//            // โหลดใหม่พร้อม navigation (ชื่อคณะ)
//            user = await _context.DataUser
//                .Include(u => u.Role)
//                .Include(u => u.Faculty)
//                .Include(u => u.Position)
//                .FirstAsync(u => u.Email == email);

//            // ---- re-signin เพื่ออัปเดต Claims (faculty ใหม่) ----
//            var displayName = $"{user.First_name} {user.Surname}".Trim();

//            var claims = new List<Claim>
//                {
//                    new Claim(ClaimTypes.NameIdentifier, user.Student_id ?? email),
//                    new Claim(ClaimTypes.Name, string.IsNullOrEmpty(displayName) ? email : displayName),
//                    new Claim(ClaimTypes.Email, user.Email ?? email),
//                };

//            if (user.Role != null && !string.IsNullOrEmpty(user.Role.Role_name2))
//            {
//                claims.Add(new Claim(ClaimTypes.Role, user.Role.Role_name2));
//            }

//            if (user.Faculty != null && !string.IsNullOrEmpty(user.Faculty.Faculty_name))
//            {
//                claims.Add(new Claim("faculty", user.Faculty.Faculty_name));
//            }

//            if (user.Position != null && !string.IsNullOrEmpty(user.Position.Position_name))
//            {
//                claims.Add(new Claim("position", user.Position.Position_name));
//            }

//            var claimsIdentity = new ClaimsIdentity(
//                claims,
//                CookieAuthenticationDefaults.AuthenticationScheme);

//            await HttpContext.SignInAsync(
//                CookieAuthenticationDefaults.AuthenticationScheme,
//                new ClaimsPrincipal(claimsIdentity));

//            // กลับไปหน้าเดิม (หรือหน้าแรก)
//            return LocalRedirect(model.ReturnUrl ?? "/");
//        }
//        public IActionResult Index()
//        {
//            return View();
//        }
//    }
//}
