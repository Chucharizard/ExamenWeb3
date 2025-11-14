using System.ComponentModel.DataAnnotations;

namespace WebAPI1.Models.DTOs
{
    public class CreateProveedorDto
    {
        [Required]
        [MaxLength(200)]
        public string RazonSocial { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Contacto { get; set; } = string.Empty;
    }
}
