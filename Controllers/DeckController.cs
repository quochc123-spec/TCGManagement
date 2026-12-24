using TCGManagement.Data;
using TCGManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace TCGManagement.Controllers
{
    public class DeckController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DeckController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: /Deck
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var query = _context.Decks
                .Include(d => d.DeckCards)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                query = query.Where(d => d.UserId == userId);
            }

            var decks = await query
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();

            return View(decks);
        }

        // GET: /Deck/Create
        [Authorize]
        public IActionResult Create()
        {
            if (!_context.Cards.Any())
            {
                TempData["Error"] = "Không thể tạo bộ bài khi thư viện thẻ bài đang trống.";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        // POST: /Deck/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(Deck deck)
        {
            if (!await _context.Cards.AnyAsync())
            {
                TempData["Error"] = "Không thể tạo bộ bài khi thư viện thẻ bài đang trống.";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                deck.CreatedAt = DateTime.UtcNow;
                deck.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                _context.Decks.Add(deck);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Builder), new { id = deck.Id });
            }
            return View(deck);
        }

        // GET: /Deck/Builder/5
        [Authorize]
        public async Task<IActionResult> Builder(int id, string? searchString)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var deck = await _context.Decks
                .Include(d => d.DeckCards)
                .ThenInclude(dc => dc.Card)
                .FirstOrDefaultAsync(d => d.Id == id &&
                    (User.IsInRole("Admin") || d.UserId == userId));

            if (deck == null) return NotFound();

            var cardQuery = _context.Cards.Include(c => c.CardSet).AsQueryable();
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                cardQuery = cardQuery.Where(c => c.Name.Contains(searchString));
            }

            ViewBag.AvailableCards = await cardQuery.OrderBy(c => c.Name).ToListAsync();
            ViewBag.SearchString = searchString;

            return View(deck);
        }

        // POST: /Deck/AddCard
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> AddCard(int deckId, int cardId, bool isSideDeck = false)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var deck = await _context.Decks
                .FirstOrDefaultAsync(d => d.Id == deckId &&
                    (User.IsInRole("Admin") || d.UserId == userId));
            if (deck == null) return Forbid();

            if (!await _context.Cards.AnyAsync(c => c.Id == cardId))
            {
                TempData["Error"] = "Không thể thêm thẻ vì thẻ bài không tồn tại.";
                return RedirectToAction(nameof(Builder), new { id = deckId });
            }

            var existing = await _context.DeckCards
                .FirstOrDefaultAsync(dc => dc.DeckId == deckId && dc.CardId == cardId && dc.IsSideDeck == isSideDeck);

            if (existing != null)
            {
                if (existing.Quantity < 60)
                {
                    existing.Quantity += 1;
                }
            }
            else
            {
                _context.DeckCards.Add(new DeckCard
                {
                    DeckId = deckId,
                    CardId = cardId,
                    IsSideDeck = isSideDeck,
                    Quantity = 1
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Builder), new { id = deckId });
        }

        // POST: /Deck/RemoveCard
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> RemoveCard(int deckId, int cardId, bool isSideDeck = false)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var deck = await _context.Decks
                .FirstOrDefaultAsync(d => d.Id == deckId &&
                    (User.IsInRole("Admin") || d.UserId == userId));
            if (deck == null) return Forbid();

            var existing = await _context.DeckCards
                .FirstOrDefaultAsync(dc => dc.DeckId == deckId && dc.CardId == cardId && dc.IsSideDeck == isSideDeck);

            if (existing != null)
            {
                if (existing.Quantity > 1)
                {
                    existing.Quantity -= 1;
                }
                else
                {
                    _context.DeckCards.Remove(existing);
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Builder), new { id = deckId });
        }
    }
}

