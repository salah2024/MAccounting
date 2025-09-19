using Accounting.Common.Dto;
using Accounting.Application.Services.UserSection.RoleTranslate.Queries.GetAllRoleTranslate;


namespace Accounting.Application.Interface.UserSection.RoleTranslate.Queries.GetAllRoleTranslate;

public interface IGetAllRoleTranslateService
{
    ResultDto<List<ResultGetAllRoleTranslateDto>> GetAllRoleTranslates(RequestGetAllRoleTranslateDto reqFrm);
}