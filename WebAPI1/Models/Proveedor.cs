using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebAPI1.Models
{
    public class Proveedor
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string RazonSocial { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Contacto { get; set; } = string.Empty;

         
        [JsonIgnore] 
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
