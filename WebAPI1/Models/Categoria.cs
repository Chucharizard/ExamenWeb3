using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebAPI1.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Descripcion { get; set; } = string.Empty;

       
        [JsonIgnore] 
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
