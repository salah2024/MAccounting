using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.GetAccountingHeadCostCenterWithId;



public class RequestGetAccountingHeadCostCenterWithIdDto
{
       
    [Required(ErrorMessage = "لطفا {0} راوارد نمایید" )]
    public Guid AccountingHeadCostCenterId { get; set; }
}