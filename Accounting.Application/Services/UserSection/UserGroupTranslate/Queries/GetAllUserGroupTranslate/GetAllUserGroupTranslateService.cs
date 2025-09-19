using Accounting.Application.Interface.UserSection.UserGroupTranslate.Queries.GetAllUserGroupTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.UserGroupTranslate.Queries.GetAllUserGroupTranslate;

public class GetAllUserGroupTranslateService: IGetAllUserGroupTranslateService
{
    private IDataBaseContext _context;

    public GetAllUserGroupTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllUserGroupTranslateDto>> GetAllUserGroupTranslate(RequestGetAllUserGroupTranslateDto reqFrm)
    {
        List<ResultGetAllUserGroupTranslateDto> lstAllUserGroupTranslate = _context.UserGroupTranslates.Where(u => u.UserGroupId == reqFrm.UserGroupId)
            .Select(item => new ResultGetAllUserGroupTranslateDto()
            {
                Name = item.Name,
                Description = item.Description,
                LanguageName = item.Language.Name,
                Id = item.ID
            }).ToList();
        return new ResultDto<List<ResultGetAllUserGroupTranslateDto>>()
        {
            IsSuccess = true,
            Data = lstAllUserGroupTranslate,
            Message = "The list was returned correctly",
            ListCount = lstAllUserGroupTranslate.Count
        };
    }
}