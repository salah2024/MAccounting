using Accounting.Application.Services.UserSection.Role.Queries.GetAllRolesForCheckBox;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.Role.Queries.GetAllRolesForCheckBox;

public interface IGetAllRolesForCheckBoxService
{
    ResultDto<List<ResultAllRolesForCheckBoxDto>> GetAllRoles(ResultGetTokenDto resultGetTokenDto);
}