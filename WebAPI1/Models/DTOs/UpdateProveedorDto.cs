using System.ComponentModel.DataAnnotations;

namespace WebAPI1.Models.DTOs
{
    public class UpdateProveedorDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string RazonSocial { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Contacto { get; set; } = string.Empty;
    }
}
