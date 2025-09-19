using Accounting.Application.Services.Common.GetAllRolesCommon;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Common.GetAllRoles;

public interface IGetAllRolesCommonService
{
    Task<ResultDto<List<ResultAllRolesCommonDto>>> GetAllRoles();
}
