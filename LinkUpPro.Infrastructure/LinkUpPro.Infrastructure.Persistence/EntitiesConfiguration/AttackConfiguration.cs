using LinkUpPro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfiguration
{
    public class AttackConfiguration : IEntityTypeConfiguration<Attack>
    {
        public void Configure(EntityTypeBuilder<Attack> builder)
        {
            builder.ToTable("Attacks", t =>
            {
                t.HasCheckConstraint("CK_Attack_RowRange", "[Row] >= 1 AND [Row] <= 12");
                t.HasCheckConstraint("CK_Attack_ColRange", "[Column] >= 1 AND [Column] <= 12");
            });

            builder.HasKey(x => x.Id);

            // Prevent the same player from attacking the same coordinates twice in a game
            builder.HasIndex(x => new { x.GameId, x.AttackerId, x.Row, x.Column })
                .IsUnique();

            // Relationships
            builder.HasOne(x => x.Game)
                .WithMany(g => g.Attacks)
                .HasForeignKey(x => x.GameId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Attacker)
                .WithMany()
                .HasForeignKey(x => x.AttackerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
