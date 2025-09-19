using Accounting.Common.Attributes;

namespace Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Forms;

/// <summary>
/// تارگت های محصولات
/// </summary>
public class VisitorTargetDetailDto
{
    /// <summary>
    /// تارگت پولی
    /// </summary>
    [MoneyGreaterThanZero]
    [CheckValueHasDecimal]
    public decimal? PriceTarget { get; set; }

    /// <summary>
    /// تارگت حجمی
    /// </summary>
    [MinValue(1)]
    public int? VolumeTarget { get; set; }

    /// <summary>
    /// واحد تارگت حجمی
    /// </summary>
    public Guid? UnitId { get; set; }
}

public class VisitorTargetDetailDtoComparer : IEqualityComparer<VisitorTargetDetailDto>
{
    public bool Equals(VisitorTargetDetailDto? x, VisitorTargetDetailDto? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (ReferenceEquals(x, null)) return false;
        if (ReferenceEquals(y, null)) return false;
        if (x.GetType() != y.GetType()) return false;
        return Nullable.Equals(x.UnitId, y.UnitId);
    }

    public int GetHashCode(VisitorTargetDetailDto obj)
    {
        return HashCode.Combine(obj.UnitId);
    }
}