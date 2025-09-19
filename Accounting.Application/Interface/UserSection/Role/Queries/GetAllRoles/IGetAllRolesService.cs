using Accounting.Application.Services.UserSection.Role.Queries.GetAllRoles;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.Role.Queries.GetAllRoles;

public interface IGetAllRolesService
{
    ResultDto<List<ResultAllRolesDto>> GetAllRoles(RequestAllRolesDto Request);
}