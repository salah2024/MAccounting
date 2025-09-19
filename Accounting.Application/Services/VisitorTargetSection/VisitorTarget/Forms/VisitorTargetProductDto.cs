using Accounting.Common.Attributes;

namespace Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Forms;

/// <summary>
/// محصولات تارگت ویزیتور
/// </summary>
public class VisitorTargetProductDto
{
    /// <summary>
    /// آیدی مدل محصول
    /// </summary>
    public Guid ProductModelId { get; set; }

    private HashSet<VisitorTargetDetailDto> _targetDetails = new(new VisitorTargetDetailDtoComparer());

    // تارگت های این محصول
    [RequiredList]
    public HashSet<VisitorTargetDetailDto> TargetDetails { get; set; }
        = new(new VisitorTargetDetailDtoComparer());
}

public class VisitorTargetProductDtoComparer : IEqualityComparer<VisitorTargetProductDto>
{
    public bool Equals(VisitorTargetProductDto? x, VisitorTargetProductDto? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (ReferenceEquals(x, null)) return false;
        if (ReferenceEquals(y, null)) return false;
        if (x.GetType() != y.GetType()) return false;
        return x.ProductModelId.Equals(y.ProductModelId);
    }

    public int GetHashCode(VisitorTargetProductDto obj)
    {
        return HashCode.Combine(obj.ProductModelId);
    }
}