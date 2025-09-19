using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoClass;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceIntoClass;

public interface IGetAllCustomerPlaceInfoClassService
{
    Task<ResultDto<List<ResultGetAllCustomerPlaceInfoClassDto>>> GetAllCustomerPlaceInfoClass();
}