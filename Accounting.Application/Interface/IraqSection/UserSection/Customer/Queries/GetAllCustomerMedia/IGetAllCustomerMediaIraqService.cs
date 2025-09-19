using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerMedia;
using Accounting.Application.Services.UserSection.Customer.Queries.GetAllCustomerMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllCustomerMedia;

public interface IGetAllCustomerMediaIraqService
{
    ResultDto<List<ResultGetAllCustomerMediaIraqDto>> GetAllCustomerMediaIraq(RequestGetAllCustomerMediaIraqDto request);
}