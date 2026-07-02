namespace LinkUpPro.Domain.Interfaces
{
    public record PostQueryFilter(
        string? SearchText = null,
        string? ContentType = null,
        DateTime? DateFrom = null,
        DateTime? DateTo = null,
        bool? IsEdited = null
    );
}
