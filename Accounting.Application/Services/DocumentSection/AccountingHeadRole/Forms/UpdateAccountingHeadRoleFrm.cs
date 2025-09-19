using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadRole.Forms;

public class UpdateAccountingHeadRoleFrm
{
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید" )]
    public Guid AccountingHeadRoleId { get; set; }
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید")]
    public Guid AccountingHeadId { get; set; }
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید")]
    public Guid RoleId { get; set; }
}