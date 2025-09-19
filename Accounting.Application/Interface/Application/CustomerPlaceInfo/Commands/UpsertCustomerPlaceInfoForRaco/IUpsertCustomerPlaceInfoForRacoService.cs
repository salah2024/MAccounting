using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpsertCustomerPlaceInfoForRaco;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpsertCustomerPlaceInfoForRaco;

public interface IUpsertCustomerPlaceInfoForRacoService
{
    Task<ResultDto<ResultUpsertCustomerPlaceInfoForRacoDto>> ExecuteAsync(RequestUpsertCustomerPlaceInfoForRacoDto request);
}