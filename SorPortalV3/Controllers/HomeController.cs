using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SorPortalV3.Models;
using SorPortalV3.Data;
using SorPortalV3.Models.Data_user;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace SorPortalV3.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }


        public async Task<IActionResult> Index()
        {
            var facQuota = await _context.DaySportQuotas
                .Include(q => q.Faculty)
                .Include(q => q.Sport)
                .ToListAsync();

            return View(facQuota);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
