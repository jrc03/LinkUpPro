using LinkUpPro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntitiesConfiguration
{
    public class FriendRequestConfiguration : IEntityTypeConfiguration<FriendRequest>
    {
        public void Configure(EntityTypeBuilder<FriendRequest> builder)
        {
            builder.ToTable("FriendRequests");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.PairKey)
                .IsRequired()
                .HasMaxLength(450);

            // Prevent duplicate pending requests in either direction.
            builder.HasIndex(x => x.PairKey)
                .IsUnique()
                .HasFilter("[Status] = 1"); // 1 = Pending

            // Configure relationships with Restrict to avoid cascade delete cycles
            builder.HasOne(x => x.Sender)
                .WithMany(u => u.FriendRequestsSent)
                .HasForeignKey(x => x.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Receiver)
                .WithMany(u => u.FriendRequestsReceived)
                .HasForeignKey(x => x.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
