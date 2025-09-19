namespace Accounting.Application.Services.DocumentSection.CostCenter.Commands.UpdateCostCenterParent;

public class RequestCheckValidParentIdForUpdateCostCenter
{
    public Guid CostCenterId { get; set; }
    public Guid ParentId { get; set; }
}