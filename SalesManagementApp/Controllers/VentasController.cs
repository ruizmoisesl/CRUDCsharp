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
    public class VentasController : Controller
    {
        private readonly ApplicationDBContext _context;
        private readonly ILogger<VentasController> _logger;  

        public VentasController(ApplicationDBContext context, ILogger<VentasController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Ventas
        public async Task<IActionResult> Index()
        {
            var applicationDBContext = _context.Ventas.Include(v => v.cliente);
            return View(await applicationDBContext.ToListAsync());
        }

        // GET: Ventas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ventas = await _context.Ventas
                .Include(v => v.cliente)
                .FirstOrDefaultAsync(m => m.VentaId == id);
            if (ventas == null)
            {
                return NotFound();
            }

            return View(ventas);
        }

        // GET: Ventas/Create
        public IActionResult Create()
        {
           
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "Nombre");

            var ventas = new Ventas { DateTime = DateTime.Now };
            return View(ventas);
        }

        // POST: Ventas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DateTime,Total,ClienteId")] Ventas ventas)
        {

            if (ventas.DateTime == default(DateTime))
            {
                ventas.DateTime = DateTime.Now;
            }


            _logger.LogInformation("POST Create recibido. ClienteId: {ClienteId}, Total: {Total}, DateTime: {DateTime}",
                ventas.ClienteId, ventas.Total, ventas.DateTime);

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(ventas);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Registro guardado exitosamente. ID: {Id}", ventas.VentaId);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("FOREIGN KEY") == true || ex.InnerException?.Message.Contains("ClienteId") == true)
                {
                    ModelState.AddModelError("ClienteId", "El cliente seleccionado no es válido. Por favor, seleccione un cliente existente.");
                    _logger.LogError(ex, "Error de clave foránea en ClienteId");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar la venta: " + ex.Message);
                    _logger.LogError(ex, "Error general al guardar la venta");
                }
            }
            else
            {
               
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => $"Campo {x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}")
                    .ToList();
                _logger.LogWarning("ModelState inválido en Create. Errores: {Errors}", string.Join("; ", errors));
            }

            // Recarga el SelectList si hay error
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "Nombre", ventas.ClienteId);
            return View(ventas);
        }

        // GET: Ventas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ventas = await _context.Ventas.FindAsync(id);
            if (ventas == null)
            {
                return NotFound();
            }

            // Asume "Nombre" para display; ajusta si es diferente
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "Nombre", ventas.ClienteId);
            return View(ventas);
        }

        // POST: Ventas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("VentaId,DateTime,Total,ClienteId")] Ventas ventas)
        {
            if (id != ventas.VentaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ventas);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VentasExists(ventas.VentaId))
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
                    ModelState.AddModelError("ClienteId", "El cliente seleccionado no es válido.");
                    _logger.LogError(ex, "Error de clave foránea en Edit");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                    _logger.LogError(ex, "Error general al actualizar la venta");
                }
                return RedirectToAction(nameof(Index));
            }

            // Recarga el SelectList si hay error
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "Nombre", ventas.ClienteId);
            return View(ventas);
        }

        // GET: Ventas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ventas = await _context.Ventas
                .Include(v => v.cliente)
                .FirstOrDefaultAsync(m => m.VentaId == id);
            if (ventas == null)
            {
                return NotFound();
            }

            return View(ventas);
        }

        // POST: Ventas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var ventas = await _context.Ventas.FindAsync(id);
                if (ventas != null)
                {
                    _context.Ventas.Remove(ventas);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Venta eliminada exitosamente. ID: {Id}", id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar la venta con ID: {Id}", id);
                // Opcional: Agrega TempData["Error"] = "Error al eliminar."; pero por ahora, solo log
            }
            return RedirectToAction(nameof(Index));
        }

        private bool VentasExists(int id)
        {
            return _context.Ventas.Any(e => e.VentaId == id);
        }
    }
}
