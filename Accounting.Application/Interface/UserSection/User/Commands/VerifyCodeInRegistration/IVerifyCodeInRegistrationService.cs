using Accounting.Application.Services.UserSection.User.Commands.VerifyCodeInRegistration;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.VerifyCodeInRegistration;

public interface IVerifyCodeInRegistrationService
{
    /// <summary>
    /// تایید کردن کد هنگام ثبت نام
    /// </summary>
    /// <returns></returns>
    Task<ResultDto<ResultVerifyCodeInRegistrationDto>> ExecuteAsync(RequestVerifyCodeInRegistrationDto request);
}