using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.UpdateUser;

public interface IUpdateUserService
{
    ResultDto UpdateUser(UserUpdateFrm request);
}