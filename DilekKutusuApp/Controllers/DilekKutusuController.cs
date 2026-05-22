using DilekKutusuApp.Data;
using DilekKutusuApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DilekKutusuApp.Controllers;

[Authorize]
public class DilekKutusuController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public DilekKutusuController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        var wishes = await _context.ComplaintWishes
            .Include(w => w.Category)
            .Include(w => w.AdminResponses)
            .Where(w => w.StudentId == userId)
            .OrderByDescending(w => w.CreatedDate)
            .ToListAsync();
            
        return View(wishes);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Description,CategoryId")] ComplaintWish complaintWish)
    {
        if (ModelState.IsValid)
        {
            complaintWish.StudentId = _userManager.GetUserId(User)!;
            complaintWish.CreatedDate = DateTime.Now;
            complaintWish.IsApproved = false;
            
            _context.Add(complaintWish);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", complaintWish.CategoryId);
        return View(complaintWish);
    }
}
