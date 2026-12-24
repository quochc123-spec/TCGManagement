using TCGManagement.Data;
using TCGManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace TCGManagement.Controllers
{
    public class CardSetController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CardSetController(ApplicationDbContext context)
        {
            _context = context;
        }
        //GET: /CardSet
        public async Task<IActionResult> Index()
        {
            var cardSets = await _context.CardSets
            .Include(cs => cs.Cards)
            .OrderByDescending(cs => cs.ReleaseDate)
            .ToListAsync();

            return View(cardSets);
        }
        //GET: /CardSet/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new CardSet { ReleaseDate = DateTime.Today });
        }
        //POST: /CardSet/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CardSet cardSet)
        {
            cardSet.Code = cardSet.Code.Trim().ToUpper();

            if (await _context.CardSets.AnyAsync(cs => cs.Code == cardSet.Code))
            {
                ModelState.AddModelError("Code", "Mã bộ mở rộng này đã tồn tại.");
            }

            if (ModelState.IsValid)
            {
                _context.CardSets.Add(cardSet);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(cardSet);
        }
        //GET: /CardSet/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var cardSet = await _context.CardSets.FindAsync(id);
            if (cardSet == null) return NotFound();

            return View(cardSet);
        }
        //POST: /CardSet/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, CardSet cardSet)
        {
            if (id != cardSet.Id) return NotFound();

            cardSet.Code = cardSet.Code.Trim().ToUpper();

            if (await _context.CardSets.AnyAsync(cs => cs.Code == cardSet.Code && cs.Id != cardSet.Id))
            {
                ModelState.AddModelError("Code", "Mã bộ mở rộng này đã được dùng cho bộ khác.");
            }

            if (ModelState.IsValid)
            {
                _context.Update(cardSet);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(cardSet);
        }
        //GET: /CardSet/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var cardSet = await _context.CardSets
                .Include(cs => cs.Cards)
                .FirstOrDefaultAsync(cs => cs.Id == id);

            if (cardSet == null) return NotFound();

            return View(cardSet);
        }
        //POST: /CardSet/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cardSet = await _context.CardSets
                .Include(cs => cs.Cards)
                .FirstOrDefaultAsync(cs => cs.Id == id);

            if (cardSet == null) return NotFound();

            if (cardSet.Cards.Any())
            {
                ModelState.AddModelError(string.Empty, "Không thể xóa bộ mở rộng đang có thẻ bài. Hãy xóa hoặc chuyển thẻ sang bộ khác trước.");
                return View("Delete", cardSet);
            }

            _context.CardSets.Remove(cardSet);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
