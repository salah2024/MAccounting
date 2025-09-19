namespace Accounting.Application.Services.DistributeSection.VisitorBasePlan.Forms;

public class UpdateVisitorConstantRouteFrm
{
    public Guid Id { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public long NumOfUnPlanVisits { get; set; }
    public string? Description { get; set; }
}