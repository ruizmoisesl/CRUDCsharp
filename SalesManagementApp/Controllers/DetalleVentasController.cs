using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesManagementApp.Data;
using SalesManagementApp.Models;

namespace SalesManagementApp.Controllers
{
    public class DetalleVentasController : Controller
    {
        private readonly ApplicationDBContext _context;
        private readonly ILogger<DetalleVentasController> _logger;

        public DetalleVentasController(ApplicationDBContext context, ILogger<DetalleVentasController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: DetalleVentas
        public async Task<IActionResult> Index()
        {
            var detalleVentas = _context.DetalleVentas
                .Include(d => d.venta)
                .Include(d => d.producto);
            return View(await detalleVentas.ToListAsync());
        }

        // GET: DetalleVentas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleVentas = await _context.DetalleVentas
                .Include(d => d.venta)
                .Include(d => d.producto)
                .FirstOrDefaultAsync(m => m.DetalleVentaId == id);
            if (detalleVentas == null)
            {
                return NotFound();
            }

            return View(detalleVentas);
        }

        // GET: DetalleVentas/Create
        public IActionResult Create()
        {
            // SelectList para VentaId (muestra ID o un campo display como "DateTime" o "Cliente.Nombre"; ajusta)
            ViewData["VentaId"] = new SelectList(_context.Ventas, "VentaId", "VentaId");  // Cambia "VentaId" por un campo display mejor si lo tienes (ej: "Cliente.Nombre")
            // SelectList para ProductoId (asume "Nombre" en Productos; ajusta si es diferente)
            ViewData["ProductoId"] = new SelectList(_context.Productos, "ProductoId", "Nombre");
            return View();
        }

        // POST: DetalleVentas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VentaId,Cantidad,ProductoId,SubTotal")] DetalleVentas detalleVentas)
        {
            _logger.LogInformation("POST Create DetalleVenta: VentaId={VentaId}, ProductoId={ProductoId}, Cantidad={Cantidad}, SubTotal={SubTotal}",
                detalleVentas.VentaId, detalleVentas.ProductoId, detalleVentas.Cantidad, detalleVentas.SubTotal);

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(detalleVentas);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("DetalleVenta guardado. ID: {Id}", detalleVentas.DetalleVentaId);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("FOREIGN KEY") == true)
                {
                    if (ex.InnerException?.Message.Contains("VentaId") == true)
                        ModelState.AddModelError("VentaId", "Venta no válida. Seleccione una venta existente.");
                    else if (ex.InnerException?.Message.Contains("ProductoId") == true)
                        ModelState.AddModelError("ProductoId", "Producto no válido. Seleccione un producto existente.");
                    _logger.LogError(ex, "Error de FK en Create DetalleVenta");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar el detalle de venta: " + ex.Message);
                    _logger.LogError(ex, "Error general en Create DetalleVenta");
                }
            }
            else
            {
                var errors = ModelState.Where(x => x.Value.Errors.Count > 0)
                    .Select(x => $"Campo {x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}")
                    .ToList();
                _logger.LogWarning("ModelState inválido en Create DetalleVenta: {Errors}", string.Join("; ", errors));
            }

            ViewData["VentaId"] = new SelectList(_context.Ventas, "VentaId", "VentaId", detalleVentas.VentaId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "ProductoId", "Nombre", detalleVentas.ProductoId);
            return View(detalleVentas);
        }

        // GET: DetalleVentas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleVentas = await _context.DetalleVentas.FindAsync(id);
            if (detalleVentas == null)
            {
                return NotFound();
            }
            ViewData["VentaId"] = new SelectList(_context.Ventas, "VentaId", "VentaId", detalleVentas.VentaId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "ProductoId", "Nombre", detalleVentas.ProductoId);
            return View(detalleVentas);
        }

        // POST: DetalleVentas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DetalleVentaId,VentaId,Cantidad,ProductoId,SubTotal")] DetalleVentas detalleVentas)
        {
            if (id != detalleVentas.DetalleVentaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalleVentas);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetalleVentasExists(detalleVentas.DetalleVentaId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("FOREIGN KEY") == true)
                {
                    ModelState.AddModelError("", "Error de clave foránea al actualizar.");
                    _logger.LogError(ex, "Error de FK en Edit DetalleVenta");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al actualizar el detalle de venta: " + ex.Message);
                    _logger.LogError(ex, "Error general en Edit DetalleVenta");
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["VentaId"] = new SelectList(_context.Ventas, "VentaId", "VentaId", detalleVentas.VentaId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "ProductoId", "Nombre", detalleVentas.ProductoId);
            return View(detalleVentas);
        }

        // GET: DetalleVentas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleVentas = await _context.DetalleVentas
                .Include(d => d.venta)
                .Include(d => d.producto)
                .FirstOrDefaultAsync(m => m.DetalleVentaId == id);
            if (detalleVentas == null)
            {
                return NotFound();
            }

            return View(detalleVentas);
        }

        // POST: DetalleVentas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var detalleVentas = await _context.DetalleVentas.FindAsync(id);
                if (detalleVentas != null)
                {
                    _context.DetalleVentas.Remove(detalleVentas);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("DetalleVenta eliminado exitosamente. ID: {Id}", id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el detalle de venta con ID: {Id}", id);
                // Opcional: ModelState.AddModelError("", "Error al eliminar."); pero por ahora solo log
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DetalleVentasExists(int id)
        {
            return _context.DetalleVentas.Any(e => e.DetalleVentaId == id);
        }
    }
}
