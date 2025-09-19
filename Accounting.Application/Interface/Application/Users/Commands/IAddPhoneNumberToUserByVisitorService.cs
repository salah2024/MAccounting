using Accounting.Application.Services.Application.Users.Commands.AddPhoneNumberToUser;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Users.Commands;

public interface IAddPhoneNumberToUserByVisitorService
{
    /// <summary>
    /// افزودن شماره برای مشتری
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ResultDto<ResultAddPhoneNumberToUserDto>> ExecuteAsync(RequestAddPhoneNumberToUserDto request);
}