using LinkUpPro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfiguration
{
    public class ShipPositionConfiguration : IEntityTypeConfiguration<ShipPosition>
    {
        public void Configure(EntityTypeBuilder<ShipPosition> builder)
        {
            builder.ToTable("ShipPositions", t =>
            {
                t.HasCheckConstraint("CK_ShipPosition_RowRange", "[Row] >= 1 AND [Row] <= 12");
                t.HasCheckConstraint("CK_ShipPosition_ColRange", "[Column] >= 1 AND [Column] <= 12");
            });

            builder.HasKey(x => x.Id);

            // Prevent duplicate coordinates for the same ship
            builder.HasIndex(x => new { x.ShipId, x.Row, x.Column })
                .IsUnique();

            // Prevent overlapping ship positions for the same player in a game
            builder.HasIndex(x => new { x.GameId, x.PlayerId, x.Row, x.Column })
                .IsUnique();

            // Relationships
            builder.HasOne(x => x.Ship)
                .WithMany(s => s.Positions)
                .HasForeignKey(x => x.ShipId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
