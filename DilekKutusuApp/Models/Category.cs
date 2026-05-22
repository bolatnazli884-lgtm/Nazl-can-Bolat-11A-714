namespace DilekKutusuApp.Models;

public class Category
{
    public int Id { get; set; }
    public required string Name { get; set; }
    
    // Navigation property
    public List<ComplaintWish> ComplaintWishes { get; set; } = new();
}
