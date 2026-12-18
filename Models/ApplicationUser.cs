using Microsoft.AspNetCore.Identity;

namespace PrimeVideo.Models;

public class ApplicationUser : IdentityUser
{
    public ICollection<Favorito> Favoritos { get; set; } = new List<Favorito>();
}
