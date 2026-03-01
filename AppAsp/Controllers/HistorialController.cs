using AppAsp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppAsp.Controllers
{
    [Authorize]
    public class HistorialController : Controller
    {
        private readonly InventarioContext _context;

        public HistorialController(InventarioContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.Historials.ToListAsync());
        }
    }
}
