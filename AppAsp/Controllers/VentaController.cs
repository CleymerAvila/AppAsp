using AppAsp.Models;
using AppAsp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AppAsp.Controllers
{
    [Authorize]
    public class VentaController : Controller
    {
        private readonly InventarioContext _context;

        public VentaController(InventarioContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var productos = await _context.Ventas.Include(v => v.CodProdNavigation).ToListAsync();
            return View(productos);
        }

        public IActionResult Create()
        {
            ViewData["Productos"] = new SelectList(_context.Productos, "CodProd", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VentaViewModel model)
        {
            if(ModelState.IsValid)
            {
                var venta = new Venta()
                {
                    CodProd = model.CodProd,
                    Cantidad = model.Cantidad,
                    Precio = model.Precio,
                };
                _context.Add(venta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Productos"] = new SelectList(_context.Productos, "CodProd", "Nombre", model.CodProd);
            return View(model);
        }
    }
}
