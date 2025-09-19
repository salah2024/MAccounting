using Accounting.Application.Interface.UserSection.RoleTranslate.Queries.GetAllLanguageForRoleTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.RoleTranslate.Queries.GetAllLanguageForRoleTranslate;

public class GetAllLanguageForRoleTranslateService: IGetAllLanguageForRoleTranslateService
{
    private IDataBaseContext _context;

    public GetAllLanguageForRoleTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllLanguageForRoleTranslateDto>> GetAllLanguageForRoleTranslate()
    {
        List<ResultGetAllLanguageForRoleTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForRoleTranslateDto()
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForRoleTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}