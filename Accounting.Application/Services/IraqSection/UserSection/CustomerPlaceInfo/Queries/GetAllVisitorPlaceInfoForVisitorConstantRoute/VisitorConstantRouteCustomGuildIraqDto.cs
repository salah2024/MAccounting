namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllVisitorPlaceInfoForVisitorConstantRouteIraq;

public class VisitorConstantRouteCustomGuildDto
{
    public Guid VisitorPlanCustomGuildId { get; set; }
}

public class VisitorPlanCustomGuildDtoComparer : IEqualityComparer<VisitorConstantRouteCustomGuildDto>
{
    public bool Equals(VisitorConstantRouteCustomGuildDto? x, VisitorConstantRouteCustomGuildDto? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (ReferenceEquals(x, null)) return false;
        if (ReferenceEquals(y, null)) return false;
        if (x.GetType() != y.GetType()) return false;
        return x.VisitorPlanCustomGuildId.Equals(y.VisitorPlanCustomGuildId);
    }

    public int GetHashCode(VisitorConstantRouteCustomGuildDto obj)
    {
        return HashCode.Combine(obj.VisitorPlanCustomGuildId);
    }
}