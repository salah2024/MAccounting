using Accounting.Application.Services.UserSection.RoleTask.Queries.GetRolesForCombo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.RoleTask.Queries.GetRolesForCombo;

public interface IGetRolesForComboService
{
    public ResultDto<List<ResultAllRolesForComboDto>> GetRolesForCombo();
}