using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerPlaceInfoWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.GetCustomerPlaceInfoWithId;

public interface IGetCustomerPlaceInfoWithIdIraqService
{
    public ResultDto<ResultCustomerPlaceInfoIraqDto> GetCustomerPlaceInfoWithIdIraq(RequestCustomerPlaceInfoIraqDto Request);
}