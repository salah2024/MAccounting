using Accounting.Application.Services.UserSection.User.Commands.DeleteUserByAdmin;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.DeleteUserByAdmin;

public interface IDeleteUserByAdminService
{
    Task<ResultDto> DeleteUserByAdmin(RequestDeleteUserDto Request);
}