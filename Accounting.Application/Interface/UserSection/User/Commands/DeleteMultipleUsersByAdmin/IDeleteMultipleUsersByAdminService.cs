using Accounting.Application.Services.UserSection.User.Commands.DeleteMultipleUsersByAdmin;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.DeleteMultipleUsersByAdmin;

public interface IDeleteMultipleUsersByAdminService
{
    Task<ResultDto> DeleteMultipleUsersByAdmin(List<RequestDeleteMultipleUsersByAdminDto> reqFrm);
}