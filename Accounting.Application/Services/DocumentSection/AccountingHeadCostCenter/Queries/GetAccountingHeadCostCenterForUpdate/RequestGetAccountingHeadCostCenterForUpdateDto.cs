using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterForUpdate;



public class RequestGetAccountingHeadCostCenterForUpdateDto
{ 
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید" )]
    public Guid AccountingHeadCostCenterId { get; set; }
}