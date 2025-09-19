using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.BaseInfoTranslate.Queries.GetAllLanguageForBaseInfoTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Queries.GetAllLanguageForBaseInfoTranslate;

public class GetAllLanguageForBaseInfoTranslateService : IGetAllLanguageForBaseInfoTranslateService
{
    private readonly IDataBaseContext _context;

    public GetAllLanguageForBaseInfoTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllLanguageForBaseInfoTranslateDto>> GetAllLanguageForBaseInfoTranslate()
    {
        List<ResultGetAllLanguageForBaseInfoTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForBaseInfoTranslateDto
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForBaseInfoTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}