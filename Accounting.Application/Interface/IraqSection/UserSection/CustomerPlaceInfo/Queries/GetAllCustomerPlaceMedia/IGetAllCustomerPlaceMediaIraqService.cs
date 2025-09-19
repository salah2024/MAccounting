using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerPlaceMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceMedia;

public interface IGetAllCustomerPlaceMediaIraqService
{
    ResultDto<List<ResultGetAllCustomerPlaceMediaIraqDto>> GetAllCustomerPlaceMediaIraq(RequestGetAllCustomerPlaceMediaIraqDto request);
}