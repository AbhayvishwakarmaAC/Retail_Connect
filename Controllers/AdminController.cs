using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RetailConnect.Data;
using RetailConnect.Models;

namespace RetailConnect.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var dashboard = new AdminDashboardViewModel();

            dashboard.TotalProducts =
                await _context.Products.CountAsync();

            dashboard.ActiveProducts =
                await _context.Products.CountAsync(p => p.IsActive);

            dashboard.InactiveProducts =
                await _context.Products.CountAsync(p => !p.IsActive);

            dashboard.TotalStock =
                await _context.Products.SumAsync(p => (int?)p.Stock) ?? 0;

            return View(dashboard);
        }
    }
}