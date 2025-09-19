using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterForDetails;



public class RequestGetAccountingHeadCostCenterForDetailsDto
{ 
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید" )]
    public Guid AccountingHeadCostCenterId { get; set; }
}