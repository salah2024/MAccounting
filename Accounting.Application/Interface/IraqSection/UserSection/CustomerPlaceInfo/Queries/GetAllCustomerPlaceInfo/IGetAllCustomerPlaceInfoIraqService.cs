using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerPlaceInfo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfo;

public interface IGetAllCustomerPlaceInfoIraqService
{
    public ResultDto<List<ResultGetAllCustomerPlaceInfoIraqDto>> GetAllCustomerPlaceIraq(RequestGetAllCustomerPlaceInfoIraqDto Request);
}