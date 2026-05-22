using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace DilekKutusuApp.Models;

public class AdminResponse
{
    public int Id { get; set; }

    public int ComplaintWishId { get; set; }
    public ComplaintWish? ComplaintWish { get; set; }

    [Required, StringLength(2000)]
    public required string ResponseText { get; set; }

    public DateTime RespondedDate { get; set; } = DateTime.Now;

    public required string AdminId { get; set; }
    public IdentityUser? Admin { get; set; }
}
