using Jathagam.Domain.Common;

namespace Jathagam.Domain.Entities;

public class Remedy : BaseEntity
{
    public string DoshaName { get; set; } = string.Empty;
    public string RemedyType { get; set; } = string.Empty;
    public string DescriptionKey { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; } = 0;
}
