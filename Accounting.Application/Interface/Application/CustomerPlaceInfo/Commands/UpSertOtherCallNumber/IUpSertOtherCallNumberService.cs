using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpSertOtherCallNumber;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpSertOtherCallNumber;

public interface IUpSertOtherCallNumberService
{
    Task<ResultDto<ResultUpSertOtherCallNumberDto>> UpSertOtherCallNumberAsync(RequestUpSertOtherCallNumberDto request);
}