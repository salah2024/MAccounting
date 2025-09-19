using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.RoleTranslate.Queries.GetAllRoleTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.RoleTranslate.Queries.GetAllRoleTranslate;

public class GetAllRoleTranslateService: IGetAllRoleTranslateService
{
    private IDataBaseContext _context;

    public GetAllRoleTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllRoleTranslateDto>> GetAllRoleTranslates(RequestGetAllRoleTranslateDto reqFrm)
    {
        List<ResultGetAllRoleTranslateDto> lstGetAllRoleTranslate = _context.RoleTranslates
            .Where(g => g.RoleId == reqFrm.RoleId)
            .Select(item => new ResultGetAllRoleTranslateDto()
            {
                Id = item.ID,
                Description = item.Description,
                Name = item.Name,
                LanguageName = item.Language.Name
            }).ToList();
        return new ResultDto<List<ResultGetAllRoleTranslateDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = lstGetAllRoleTranslate,
            ListCount = lstGetAllRoleTranslate.Count
        };
    }
}