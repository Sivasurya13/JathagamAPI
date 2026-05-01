using Jathagam.Domain.Common;

namespace Jathagam.Domain.Entities;

public class SavedJathagam : SoftDeletableEntity
{
    /// <summary>Null for guest (unauthenticated) saves</summary>
    public Guid? UserId { get; set; }
    public Guid BirthDetailId { get; set; }
    public Guid ChartResultId { get; set; }

    public string Title { get; set; } = string.Empty;

    /// <summary>Unique token for public share link; null if not shared</summary>
    public string? ShareToken { get; set; }

    public User? User { get; set; }
    public BirthDetail BirthDetail { get; set; } = null!;
    public ChartResult ChartResult { get; set; } = null!;
}
