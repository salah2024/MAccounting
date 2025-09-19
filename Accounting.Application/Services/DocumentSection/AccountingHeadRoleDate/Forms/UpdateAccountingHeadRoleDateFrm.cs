using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadRoleDate.Forms;

public class UpdateAccountingHeadRoleDateFrm
{
    public Guid AccountingHeadRoleDateId { get; set; }
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید")]
    public Guid AccountingHeadRoleId { get; set; }
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید")]
    public DateTime FromDate { get; set; }
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید")]
    public DateTime ToDate { get; set; }
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید")]
    public string DaysNum { get; set; }
}