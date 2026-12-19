using TCGManagement.Data;
using TCGManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
        public async Task<IActionResult> Index()
        {
            var decks = await _context.Decks
                .Include(d => d.DeckCards)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();

            return View(decks);
        }

        // GET: /Deck/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Deck/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Deck deck)
        {
            if (ModelState.IsValid)
            {
                deck.CreatedAt = DateTime.UtcNow;
                _context.Decks.Add(deck);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Builder), new { id = deck.Id });
            }
            return View(deck);
        }

        // GET: /Deck/Builder/5
        public async Task<IActionResult> Builder(int id, string? searchString)
        {
            var deck = await _context.Decks
                .Include(d => d.DeckCards)
                .ThenInclude(dc => dc.Card)
                .FirstOrDefaultAsync(d => d.Id == id);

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
        public async Task<IActionResult> AddCard(int deckId, int cardId, bool isSideDeck = false)
        {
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
        public async Task<IActionResult> RemoveCard(int deckId, int cardId, bool isSideDeck = false)
        {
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

