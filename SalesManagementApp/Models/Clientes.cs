using System.ComponentModel.DataAnnotations;

namespace SalesManagementApp.Models
{
    public class Clientes
    {
        [Key]
        public int ClienteId { get; set; }
        public required string Nombre { get; set; }
        public required string Direccion { get; set; }
        public required string Telefono { get; set; }
    }
}
