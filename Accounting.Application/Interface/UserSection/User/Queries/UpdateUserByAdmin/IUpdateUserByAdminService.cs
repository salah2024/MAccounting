using Accounting.Application.Services.UserSection.User.Commands.UpdateUserByAdmin;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.UpdateUserByAdmin;

public interface IUpdateUserByAdminService
{
    public ResultDto<ResultUpdateUserByAdminDto> UpdateUserByAdmin(UserUpdateUserByAdminFrm Request);
}