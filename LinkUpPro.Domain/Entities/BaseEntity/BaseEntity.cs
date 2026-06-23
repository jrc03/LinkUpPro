namespace LinkUpPro.Domain.Entities
{
    public abstract class BaseEntity<TKey>
    {
        public required TKey Id {get; set;}

    }
}