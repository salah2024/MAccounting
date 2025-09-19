using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.CreateCustomerPlaceInfoForIraq;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands;

public interface ICreateCustomerPlaceInfoForIraqService
{
    /// <summary>
    /// ایجاد مغازه برای عراق
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ResultDto<ResultCreateCustomerPlaceInfoForIraqDto>> ExecuteAsync(RequestCreateCustomerPlaceInfoForIraqDto request);
}