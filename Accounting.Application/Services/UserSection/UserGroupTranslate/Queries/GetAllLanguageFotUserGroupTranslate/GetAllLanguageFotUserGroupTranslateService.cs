using Accounting.Application.Interface.UserSection.UserGroupTranslate.Queries.GetAllLanguageFotUserGroupTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.UserGroupTranslate.Queries.GetAllLanguageFotUserGroupTranslate;

public class GetAllLanguageFotUserGroupTranslateService: IGetAllLanguageFotUserGroupTranslateService
{
    private IDataBaseContext _context;

    public GetAllLanguageFotUserGroupTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllLanguageForUserGroupTranslateDto>> GetAllLanguageFotUserGroupTranslate()
    {
        List<ResultGetAllLanguageForUserGroupTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForUserGroupTranslateDto()
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForUserGroupTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}