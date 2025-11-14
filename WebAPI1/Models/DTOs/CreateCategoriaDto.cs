using System.ComponentModel.DataAnnotations;

namespace WebAPI1.Models.DTOs
{
    public class CreateCategoriaDto
    {
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Descripcion { get; set; } = string.Empty;
    }
}
