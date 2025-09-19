using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.BaseInfoTypeTranslate.Queries.GetAllLanguageForBaseInfoTypeTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetAllLanguageForBaseInfoTypeTranslate;



public class GetAllLanguageForBaseInfoTypeTranslateService : IGetAllLanguageForBaseInfoTypeTranslateService
{
    private readonly IDataBaseContext _context;

    public GetAllLanguageForBaseInfoTypeTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllLanguageForBaseInfoTypeTranslateDto>> GetAllLanguageForBaseInfoTypeTranslate()
    {
        List<ResultGetAllLanguageForBaseInfoTypeTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForBaseInfoTypeTranslateDto
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForBaseInfoTypeTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}