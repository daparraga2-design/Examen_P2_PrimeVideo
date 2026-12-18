using System.ComponentModel.DataAnnotations;

namespace PrimeVideo.Models;

public class Favorito
{
    public int Id { get; set; }

    [Required]
    public string UsuarioId { get; set; } = string.Empty;

    public int ContenidoId { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public ApplicationUser Usuario { get; set; } = null!;
}
