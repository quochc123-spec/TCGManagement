using System.ComponentModel.DataAnnotations;

namespace TCGManagement.Models
{
    public class DeckCard
    {
        public int DeckId { get; set; }
        public Deck? Deck { get; set; }

        public int CardId { get; set; }
        public Card? Card { get; set; }

        [Range(1, 60, ErrorMessage = "Số lượng lá bài phải từ 1 đến 60")]
        public int Quantity { get; set; } = 1;

        public bool IsSideDeck { get; set; } = false;
    }
}
