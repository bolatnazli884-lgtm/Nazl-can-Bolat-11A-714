using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DilekKutusuApp.Data;

using DilekKutusuApp.Models;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<ComplaintWish> ComplaintWishes { get; set; }
    public DbSet<AdminResponse> AdminResponses { get; set; }
}
