using Accounting.Application.Services.Application.Users.Commands.UpSertSocialNumber;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Users.Commands.UpSertSocialNumber;

public interface IUpSertSocialNumberService
{
    Task<ResultDto<List<ResultUpSertSocialNumberDto>>> UpSertSocialNumbersAsync(List<RequestUpSertSocialNumberDto> request);
}