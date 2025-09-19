using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerPlaceInfoClass;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceIntoClass;

public interface IGetAllCustomerPlaceInfoClassIraqService
{
    Task<ResultDto<List<ResultGetAllCustomerPlaceInfoClassIraqDto>>> GetAllCustomerPlaceInfoClassIraq();
}