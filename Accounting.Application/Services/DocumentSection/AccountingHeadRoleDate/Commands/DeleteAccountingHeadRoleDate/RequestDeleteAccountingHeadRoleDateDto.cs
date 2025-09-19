using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadRoleDate.Commands.DeleteAccountingHeadRoleDate;

public class RequestDeleteAccountingHeadRoleDateDto
{ 
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید" )]
    public Guid AccountingHeadRoleDateId { get; set; }
}