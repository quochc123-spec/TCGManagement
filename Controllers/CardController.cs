using TCGManagement.Data;
using TCGManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace TCGManagement.Controllers
{
    public class CardController : Controller
    {       
            private readonly ApplicationDbContext _context;
            private readonly IWebHostEnvironment _webHostEnvironment;

            public CardController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
            {
                _context = context;
                _webHostEnvironment = webHostEnvironment;
            }

            // GET: /Card
            public async Task<IActionResult> Index(string? searchString, int? setId)
            {
                var query = _context.Cards
                    .Include(c => c.CardSet)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchString))
                {
                    query = query.Where(c => c.Name.Contains(searchString));
                }

                if (setId.HasValue)
                {
                    query = query.Where(c => c.CardSetId == setId.Value);
                }

                ViewBag.CardSets = new SelectList(await _context.CardSets.ToListAsync(), "Id", "Name", setId);
                ViewBag.SearchString = searchString;

                return View(await query.OrderByDescending(c => c.Id).ToListAsync());
            }

            // GET: /Card/Details/5
            public async Task<IActionResult> Details(int? id)
            {
                if (id == null) return NotFound();

                var card = await _context.Cards
                    .Include(c => c.CardSet)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (card == null) return NotFound();

                return View(card);
            }

            // GET: /Card/Create
            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> Create()
            {
                ViewBag.CardSets = new SelectList(await _context.CardSets.ToListAsync(), "Id", "Name");
                return View();
            }

            // POST: /Card/Create
            [HttpPost]
            [ValidateAntiForgeryToken]
            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> Create(Card card, IFormFile? imageFile)
            {
                if (ModelState.IsValid)
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        card.ImageUrl = await SaveImageAsync(imageFile);
                    }

                    _context.Add(card);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.CardSets = new SelectList(await _context.CardSets.ToListAsync(), "Id", "Name", card.CardSetId);
                return View(card);
            }

            // GET: /Card/Edit/5
            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> Edit(int? id)
            {
                if (id == null) return NotFound();

                var card = await _context.Cards.FindAsync(id);
                if (card == null) return NotFound();

                ViewBag.CardSets = new SelectList(await _context.CardSets.ToListAsync(), "Id", "Name", card.CardSetId);
                return View(card);
            }

            // POST: /Card/Edit/5
            [HttpPost]
            [ValidateAntiForgeryToken]
            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> Edit(int id, Card card, IFormFile? imageFile)
            {
                if (id != card.Id) return NotFound();

                if (ModelState.IsValid)
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        DeleteOldImage(card.ImageUrl);
                        card.ImageUrl = await SaveImageAsync(imageFile);
                    }

                    _context.Update(card);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.CardSets = new SelectList(await _context.CardSets.ToListAsync(), "Id", "Name", card.CardSetId);
                return View(card);
            }

            // GET: /Card/Delete/5
            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> Delete(int? id)
            {
                if (id == null) return NotFound();

                var card = await _context.Cards
                    .Include(c => c.CardSet)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (card == null) return NotFound();

                return View(card);
            }

            // POST: /Card/Delete/5
            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            [Authorize(Roles = "Admin")]
            public async Task<IActionResult> DeleteConfirmed(int id)
            {
                var card = await _context.Cards.FindAsync(id);
                if (card != null)
                {
                    DeleteOldImage(card.ImageUrl);
                    _context.Cards.Remove(card);
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            private async Task<string> SaveImageAsync(IFormFile imageFile)
            {
                string uploadFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "cards");
                Directory.CreateDirectory(uploadFolder);

                string fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
                string filePath = Path.Combine(uploadFolder, fileName);

                using var fileStream = new FileStream(filePath, FileMode.Create);
                await imageFile.CopyToAsync(fileStream);

                return $"/images/cards/{fileName}";
            }

            private void DeleteOldImage(string? imageUrl)
            {
                if (string.IsNullOrEmpty(imageUrl)) return;

                string relativePath = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
                string fullPath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath);

                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }
        }
    }

