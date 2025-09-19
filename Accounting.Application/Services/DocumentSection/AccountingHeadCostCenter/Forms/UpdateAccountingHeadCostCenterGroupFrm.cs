using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Forms;

public class UpdateAccountingHeadCostCenterFrm
{
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید")]
    public Guid AccountingHeadCostCenterId { get; set; }
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید")]
    public Guid AccountingHeadId { get; set; }
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید")]
    public Guid CostCenterId { get; set; }
}