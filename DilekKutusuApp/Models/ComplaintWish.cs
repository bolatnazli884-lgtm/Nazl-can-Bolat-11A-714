using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace DilekKutusuApp.Models;

public class ComplaintWish
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public bool IsApproved { get; set; } = false;

    // Foreign Keys
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public string StudentId { get; set; } = string.Empty;
    public IdentityUser? Student { get; set; }

    // Navigation property
    public List<AdminResponse> AdminResponses { get; set; } = new();
}
