using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.ChangePasswordUserByAdmin;

public interface IChangePasswordUserByAdminService
{
    Task<ResultDto> ChangePasswordUserByAdmin(ChangePasswordUserByAdminFrm reFrm);
}