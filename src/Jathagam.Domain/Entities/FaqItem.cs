using Jathagam.Domain.Common;

namespace Jathagam.Domain.Entities;

public class FaqItem : BaseEntity
{
    public string QuestionKey { get; set; } = string.Empty;
    public string AnswerKey { get; set; } = string.Empty;
    public int SortOrder { get; set; } = 0;
    public bool IsActive { get; set; } = true;
}
