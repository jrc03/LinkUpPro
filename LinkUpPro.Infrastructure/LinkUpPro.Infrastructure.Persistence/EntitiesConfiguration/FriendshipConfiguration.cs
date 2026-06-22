using LinkUpPro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfiguration
{
    public class FriendshipConfiguration : IEntityTypeConfiguration<Friendship>
    {
        public void Configure(EntityTypeBuilder<Friendship> builder)
        {
            builder.ToTable("Friendships", t => t.HasCheckConstraint("CK_Friendship_UserOrder", "[User1Id] < [User2Id]"));

            builder.HasKey(x => x.Id);

            // Enforce bidirectional uniqueness by ordering User1Id < User2Id
            builder.HasIndex(x => new { x.User1Id, x.User2Id })
                .IsUnique();

            // Configure relationships with Restrict to avoid cascade delete cycles
            builder.HasOne(x => x.User1)
                .WithMany(u => u.FriendshipsInitiated)
                .HasForeignKey(x => x.User1Id)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.User2)
                .WithMany(u => u.FriendshipsReceived)
                .HasForeignKey(x => x.User2Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
