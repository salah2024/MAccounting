using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetMediaTypeForCustomerMedia;
using Accounting.Application.Services.UserSection.Customer.Queries.GetMediaTypeForCustomerMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetMediaTypeForCustomerMedia;

public interface IGetMediaTypeForCustomerMediaIraqService
{
    ResultDto<List<ResultMediaTypeForCustomerMediaIraqDto>> GetMediaTypeForCustomerMediaIraq();
}