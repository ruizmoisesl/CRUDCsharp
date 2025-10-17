using SalesManagementApp.Models;

namespace SalesManagementApp.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalVentas { get; set; }
        public decimal TotalVentasMes { get; set; } 
        public int TotalClientes { get; set; }
        public int TotalProductos { get; set; }

        public double ProductosActivosPorcentaje { get; set; }

        public IEnumerable<Ventas> VentasRecientes { get; set; } = new List<Ventas>();
        public IEnumerable<Clientes> TopClientes { get; set; } = new List<Clientes>();  
        public IEnumerable<Productos> ProductosMasVendidos { get; set; } = new List<Productos>();  

        public decimal TotalGeneral { get; set; } 
    }
}
