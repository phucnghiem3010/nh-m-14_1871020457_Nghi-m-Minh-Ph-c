using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GymManagement.Models;
using GymManagement.Data;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly GymDbContext _context;

    public HomeController(ILogger<HomeController> logger, GymDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Check if user is logged in, redirect to appropriate dashboard
        var userId = HttpContext.Session.GetInt32("UserId");
        var vaiTro = HttpContext.Session.GetString("VaiTro");

        if (userId.HasValue)
        {
            if (vaiTro == "Admin")
                return RedirectToAction("Index", "ThongKe");
            else
                return RedirectToAction("Dashboard", "Member");
        }

        // Get top 3 packages for the landing page pricing section
        var goiTaps = await _context.GoiTaps
            .Where(g => !g.DaXoa)
            .OrderBy(g => g.Gia)
            .Take(3)
            .ToListAsync();

        // Get stats for landing page
        var totalMembers = await _context.NguoiDungs.CountAsync(n => !n.DaXoa && n.VaiTro == "Member");
        var totalPackages = await _context.GoiTaps.CountAsync(g => !g.DaXoa);

        ViewBag.GoiTaps = goiTaps;
        ViewBag.TotalMembers = totalMembers;
        ViewBag.TotalPackages = totalPackages;

        return View();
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
