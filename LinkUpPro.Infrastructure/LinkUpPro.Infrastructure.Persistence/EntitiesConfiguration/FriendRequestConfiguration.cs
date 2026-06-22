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

            // Prevent duplicate pending requests between the same Sender and Receiver
            builder.HasIndex(x => new { x.SenderId, x.ReceiverId })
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
