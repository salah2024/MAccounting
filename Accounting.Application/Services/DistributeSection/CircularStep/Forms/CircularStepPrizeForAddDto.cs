using Accounting.Common.Attributes;

namespace Accounting.Application.Services.DistributeSection.CircularStep.Forms;

/// <summary>
/// مدل محصول و تعداد جایزه ی پله بخشنامه
/// </summary>
public class CircularStepPrizeForAddDto
{
    /// <summary>
    /// آیدی مدل محصولی که قرار است به عنوان جایزه در نظر گرفته شود
    /// </summary>
    public Guid ProductModelId { get; set; }

    /// <summary>
    /// آیدی واحد این مدل محصول
    /// </summary>
    public Guid UnitId { get; set; }

    /// <summary>
    /// چند واحد از این محصول به عنوان جایزه در نظر گرفته شود
    /// </summary>
    [MinValue(1)]
    public int Count { get; set; }

    /// <summary>
    /// این جایزه از چه تاریخی فعال شود
    /// </summary>
    public DateTime FromDate { get; set; }

    /// <summary>
    /// این جایزه تا چه تاریخی فعال باشد
    /// </summary>
    [GreaterThan(nameof(FromDate))]
    public DateTime ToDate { get; set; }
}

public class CircularStepPrizeForAddDtoComparer : IEqualityComparer<CircularStepPrizeForAddDto>
{
    public bool Equals(CircularStepPrizeForAddDto? x, CircularStepPrizeForAddDto? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (ReferenceEquals(x, null)) return false;
        if (ReferenceEquals(y, null)) return false;
        if (x.GetType() != y.GetType()) return false;
        return x.ProductModelId.Equals(y.ProductModelId) && x.UnitId.Equals(y.UnitId);
    }

    public int GetHashCode(CircularStepPrizeForAddDto obj)
    {
        return HashCode.Combine(obj.ProductModelId, obj.UnitId);
    }
}

/// <summary>
/// مدل محصول و تعداد جایزه ی پله بخشنامه
/// </summary>
public class CircularStepPrizeForUpdateDto : CircularStepPrizeForAddDto
{
    public bool IsActive { get; set; }
}

public class CircularStepPrizeForUpdateDtoComparer : IEqualityComparer<CircularStepPrizeForUpdateDto>
{
    public bool Equals(CircularStepPrizeForUpdateDto? x, CircularStepPrizeForUpdateDto? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (ReferenceEquals(x, null)) return false;
        if (ReferenceEquals(y, null)) return false;
        if (x.GetType() != y.GetType()) return false;
        return x.ProductModelId.Equals(y.ProductModelId) && x.UnitId.Equals(y.UnitId);
    }

    public int GetHashCode(CircularStepPrizeForUpdateDto obj)
    {
        return HashCode.Combine(obj.ProductModelId, obj.UnitId);
    }
}