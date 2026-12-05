using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Page___Palette.Models; // <-- Match your namespace

public class ApplicationUser : IdentityUser
{
    [Required, MaxLength(80)]
    public string DisplayName { get; set; } = string.Empty;
}