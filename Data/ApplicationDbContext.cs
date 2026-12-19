using TCGManagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TCGManagement.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {

            }

            public DbSet<CardSet> CardSets { get; set; }
            public DbSet<Card> Cards { get; set; }
            public DbSet<Deck> Decks { get; set; }
            public DbSet<DeckCard> DeckCards { get; set; }

            protected override void OnModelCreating(ModelBuilder builder)
            {
                base.OnModelCreating(builder);

                // Cấu hình khóa chính phức hợp cho DeckCard
                // Dùng (DeckId, CardId, IsSideDeck) để cùng 1 lá có thể nằm ở cả Main Deck và Side Deck
                builder.Entity<DeckCard>()
                    .HasKey(dc => new { dc.DeckId, dc.CardId, dc.IsSideDeck });

                builder.Entity<DeckCard>()
                    .HasOne(dc => dc.Deck)
                    .WithMany(d => d.DeckCards)
                    .HasForeignKey(dc => dc.DeckId)
                    .OnDelete(DeleteBehavior.Cascade);

                builder.Entity<DeckCard>()
                    .HasOne(dc => dc.Card)
                    .WithMany(c => c.DeckCards)
                    .HasForeignKey(dc => dc.CardId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Đánh chỉ mục cho mã bộ mở rộng để tìm kiếm nhanh và tránh trùng lặp
                builder.Entity<CardSet>()
                    .HasIndex(cs => cs.Code)
                    .IsUnique();
            }
        }
    }

