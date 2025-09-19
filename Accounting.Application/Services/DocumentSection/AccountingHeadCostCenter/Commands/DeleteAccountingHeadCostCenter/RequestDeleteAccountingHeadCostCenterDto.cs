using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Commands.DeleteAccountingHeadCostCenter;



public class RequestDeleteAccountingHeadCostCenterDto
{ 
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید" )]
    public Guid AccountingHeadCostCenterId { get; set; }
}