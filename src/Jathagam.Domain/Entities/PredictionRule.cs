using Jathagam.Domain.Common;

namespace Jathagam.Domain.Entities;

public class PredictionRule : BaseEntity
{
    public string RuleKey { get; set; } = string.Empty;

    /// <summary>Category: personality, marriage, career, education, wealth, health, spirituality</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>JSON condition expression evaluated by the prediction engine</summary>
    public string ConditionJson { get; set; } = "{}";

    /// <summary>Translation key for the output text</summary>
    public string OutputKey { get; set; } = string.Empty;

    public int Priority { get; set; } = 0;
    public bool IsActive { get; set; } = true;

    public Guid? CreatedBy { get; set; }
}
