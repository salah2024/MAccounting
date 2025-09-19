namespace Accounting.Application.Services.DocumentSection.AccountingHead.Forms;

public class CostCenterDto
{
    public Guid CostCenterId { get; set; }
    public List<CostCenterGroupDto>? lstCostCenterGroup { get; set; }
}