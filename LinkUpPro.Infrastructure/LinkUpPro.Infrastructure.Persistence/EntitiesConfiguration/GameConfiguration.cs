using LinkUpPro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfiguration
{
    public class GameConfiguration : IEntityTypeConfiguration<Game>
    {
        public void Configure(EntityTypeBuilder<Game> builder)
        {
            builder.ToTable("Games");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.RowVersion)
                .IsRowVersion();

            // Enforce bidirectional active game uniqueness (no more than 1 active game between same two players)
            builder.Property<string>("OrderedPlayerPair")
                .HasComputedColumnSql("CASE WHEN [CreatorId] < [OpponentId] THEN [CreatorId] + '_' + [OpponentId] ELSE [OpponentId] + '_' + [CreatorId] END", stored: true);

            builder.HasIndex("OrderedPlayerPair")
                .IsUnique()
                .HasFilter("[Status] IN (1, 2)"); // 1 = SettingUp, 2 = InBattle

            // Relationships
            builder.HasOne(x => x.Creator)
                .WithMany(u => u.GamesCreated)
                .HasForeignKey(x => x.CreatorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Opponent)
                .WithMany(u => u.GamesJoined)
                .HasForeignKey(x => x.OpponentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Winner)
                .WithMany(u => u.GamesWon)
                .HasForeignKey(x => x.WinnerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
