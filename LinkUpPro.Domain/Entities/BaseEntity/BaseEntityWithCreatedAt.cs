namespace LinkUpPro.Domain.Entities
{
    public class BaseEntityWithCreatedAt<TKey> : BaseEntity<TKey>
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}