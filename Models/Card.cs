using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TCGManagement.Models
{
    public enum CardRarity
    {
        Common,
        Rare,
        SuperRare,
        UltraRare,
        SecretRare
    }
    public class Card
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên thẻ bài không được để trống")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        public string CardType { get; set; } = string.Empty; // Ví dụ: Monster, Spell, Trainer, Creature

        [StringLength(50)]
        public string? Attribute { get; set; } // Hệ/Thuộc tính: Fire, Water, Dark...

        public CardRarity Rarity { get; set; } = CardRarity.Common;

        [Column(TypeName = "decimal(18,2)")]
        public decimal EstimatedPrice { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        // Khóa ngoại tới CardSet
        public int CardSetId { get; set; }
        public CardSet? CardSet { get; set; }

        // Quan hệ N-N thông qua DeckCard
        public ICollection<DeckCard> DeckCards { get; set; } = new List<DeckCard>();
    }
}

