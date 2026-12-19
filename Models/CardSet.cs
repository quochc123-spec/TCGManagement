using System.ComponentModel.DataAnnotations;

namespace TCGManagement.Models
{
    public class CardSet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên bộ mở rộng không được để trống")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Code { get; set; } = string.Empty; // Ví dụ: "LOB", "SV01"

        public DateTime ReleaseDate { get; set; }

        // Quan hệ 1-N: Một bộ mở rộng có nhiều lá bài
        public ICollection<Card> Cards { get; set; } = new List<Card>();
    }
}

