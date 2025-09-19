namespace Accounting.Application.Services.DocumentSection.CostCenter.Commands.ChangeParentOfCostCenter;

public class RequestChangeParentOfCostCenterDto
{
        
    public Guid Id { get; set; }
       
    public Guid ParentId { get; set; }
}