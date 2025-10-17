using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesManagementApp.Models
{
    public class DetalleVentas
    {
        [Key]
        public int DetalleVentaId { get; set; }

        [Required(ErrorMessage = "La venta es requerida.")]
        [Display(Name = "ID de Venta")]
        public int VentaId { get; set; }

        [Display(Name = "Venta")]
        public virtual Ventas? venta { get; set; } 

        [Required(ErrorMessage = "La cantidad es requerida.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "El producto es requerido.")]
        [Display(Name = "ID de Producto")]
        public int ProductoId { get; set; } 

        [Display(Name = "Producto")]
        public virtual Productos? producto { get; set; } 

        [Required(ErrorMessage = "El subtotal es requerido.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El subtotal debe ser mayor a 0.")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Subtotal")]
        public decimal SubTotal { get; set; }
    }
}
