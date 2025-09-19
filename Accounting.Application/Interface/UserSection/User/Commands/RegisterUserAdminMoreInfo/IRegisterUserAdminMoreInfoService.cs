using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.RegisterUserAdminMoreInfo;

public interface IRegisterUserAdminMoreInfoService
{
    ResultDto RegisterUserAdminMoreInfo(RegisterUserAdminMoreInfoFrm Request);
}