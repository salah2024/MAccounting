namespace Accounting.Application.Services.DocumentSection.AccountingHead.Forms;

public class CostCenterForUpdateDto
{
    public Guid CostCenterId { get; set; }
    public List<CostCenterGroupForUpdateDto> lstCostCenterGroup { get; set; }
}