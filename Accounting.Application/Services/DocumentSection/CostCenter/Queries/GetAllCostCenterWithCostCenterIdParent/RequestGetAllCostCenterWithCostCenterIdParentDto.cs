namespace Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetAllCostCenterWithCostCenterIdForDocumentDetails;



public class RequestGetAllCostCenterWithCostCenterIdParentDto
{
    public Guid AccountingHeadId { get; set; } 
    public List<MainParentCostCenterIdDto> MainParentCostCenterIds { get; set; }
}