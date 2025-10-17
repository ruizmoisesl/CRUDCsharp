using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;  // Para [Column] si lo necesitas

namespace SalesManagementApp.Models
{
    public class Ventas
    {
        [Key]
        public int VentaId { get; set; }

        [Required(ErrorMessage = "La fecha y hora de la venta es requerida.")]
        [Display(Name = "Fecha y Hora")]
        public DateTime DateTime { get; set; } = DateTime.Now;  // Default a ahora, para evitar valores inválidos

        [Required(ErrorMessage = "El total de la venta es requerido.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El total debe ser mayor a 0.")]
        [Column(TypeName = "decimal(18,2)")]  // Opcional: Especifica precisión en SQL Server
        [Display(Name = "Total")]
        public decimal Total { get; set; }  // ¡Cambiado a decimal!

        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente ID")]
        public int ClienteId { get; set; }

        // Quita 'required' por ahora; hazla nullable si no siempre la cargas
        [Display(Name = "Cliente")]
        public virtual Clientes? cliente { get; set; }  // Virtual para EF lazy loading, si lo usas
    }
}
