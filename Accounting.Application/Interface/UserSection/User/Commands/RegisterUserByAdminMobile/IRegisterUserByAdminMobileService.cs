using Accounting.Application.Services.UserSection.User.Forms.RegisterUserByAdminMobile;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.RegisterUserByAdminMobile;

public interface IRegisterUserByAdminMobileService
{
    ResultDto RegisterUserByAdminMobile(RegisterUserByAdminMobileFrm request);
}