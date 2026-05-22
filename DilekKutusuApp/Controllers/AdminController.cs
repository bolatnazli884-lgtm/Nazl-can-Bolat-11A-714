using DilekKutusuApp.Data;
using DilekKutusuApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DilekKutusuApp.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public AdminController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var wishes = await _context.ComplaintWishes
            .Include(w => w.Category)
            .Include(w => w.Student)
            .Include(w => w.AdminResponses)
            .OrderByDescending(w => w.CreatedDate)
            .ToListAsync();
            
        return View(wishes);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var wish = await _context.ComplaintWishes.FindAsync(id);
        if (wish != null)
        {
            wish.IsApproved = true;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Respond(int id)
    {
        ViewBag.WishId = id;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Respond(int complaintWishId, string responseText)
    {
        if (!string.IsNullOrWhiteSpace(responseText))
        {
            var response = new AdminResponse
            {
                ComplaintWishId = complaintWishId,
                ResponseText = responseText,
                AdminId = _userManager.GetUserId(User)!,
                RespondedDate = DateTime.Now
            };
            
            _context.AdminResponses.Add(response);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        
        ViewBag.WishId = complaintWishId;
        ModelState.AddModelError("", "Yanıt boş olamaz.");
        return View();
    }

    public async Task<IActionResult> Categories()
    {
        return View(await _context.Categories.ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(string name)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            _context.Categories.Add(new Category { Name = name });
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Categories));
    }
}
