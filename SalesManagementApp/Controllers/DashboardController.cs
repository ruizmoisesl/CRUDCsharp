using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesManagementApp.Data;
using SalesManagementApp.Models;
using SalesManagementApp.Models.ViewModels;

namespace SalesManagementApp.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDBContext _context;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(ApplicationDBContext context, ILogger<DashboardController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Dashboard/Index (página principal)
        public async Task<IActionResult> Index()
        {
            try
            {
                var model = new DashboardViewModel
                {
                    // Estadísticas simples (conteos)
                    TotalVentas = await _context.Ventas.CountAsync(),
                    TotalVentasMes = await _context.Ventas
                        .Where(v => v.DateTime.Month == DateTime.Now.Month && v.DateTime.Year == DateTime.Now.Year)
                        .SumAsync(v => v.Total),
                    TotalClientes = await _context.Clientes.CountAsync(),  // Asume DbSet<Clientes>
                    TotalProductos = await _context.Productos.CountAsync(),  // Asume DbSet<Productos>
                    ProductosActivosPorcentaje = await _context.Productos.CountAsync(p => p.Stock > 0) * 100.0 /
                        (await _context.Productos.CountAsync() == 0 ? 1 : await _context.Productos.CountAsync()),

                    // Listas resumidas (top 5, ordenadas por fecha o ventas)
                    VentasRecientes = await _context.Ventas
                        .Include(v => v.cliente)  // Carga cliente para display
                        .OrderByDescending(v => v.DateTime)
                        .Take(5)
                        .ToListAsync(),
                    TopClientes = await _context.Clientes
                        .OrderByDescending(c => _context.Ventas.Where(v => v.ClienteId == c.ClienteId).Sum(v => v.Total))  // Top por ventas totales
                        .Take(5)
                        .ToListAsync(),
                    ProductosMasVendidos = await _context.Productos
                        .Include(p => p.detalleVentas)  // Asume relación inversa
                        .OrderByDescending(p => p.detalleVentas.Sum(d => d.Cantidad))
                        .Take(5)
                        .ToListAsync(),

                    // Total general de detalles
                    TotalGeneral = await _context.DetalleVentas.SumAsync(d => d.SubTotal)
                };

                _logger.LogInformation("Dashboard cargado: {TotalVentas} ventas, {TotalGeneral} total general", model.TotalVentas, model.TotalGeneral);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar dashboard");
                ModelState.AddModelError("", "Error al cargar el dashboard. Intenta recargar.");
                return View(new DashboardViewModel());  // Vista vacía si falla
            }
        }
    }
}
