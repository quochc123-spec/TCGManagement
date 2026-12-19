using System.ComponentModel.DataAnnotations;
namespace TCGManagement.Models
{
    public class Deck
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên bộ bài không được để trống")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Gắn với Id người dùng nếu sử dụng ASP.NET Core Identity
        public string? UserId { get; set; }

        // Quan hệ 1-N với bảng trung gian DeckCard
        public ICollection<DeckCard> DeckCards { get; set; } = new List<DeckCard>();
    }
}

