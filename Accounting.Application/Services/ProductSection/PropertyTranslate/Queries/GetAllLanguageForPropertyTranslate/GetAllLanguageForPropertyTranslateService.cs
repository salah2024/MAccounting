using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Queries.GetAllLanguageForPropertyTranslate;
using Accounting.Application.Services.ProductSection.PropertyTranslate.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.PropertyTranslate.Queries.GetAllLanguageForPropertyTranslate;

public class GetAllLanguageForPropertyTranslateService : IGetAllLanguageForPropertyTranslateService
{
    private readonly IDataBaseContext _context;

    public GetAllLanguageForPropertyTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllLanguageForPropertyTranslateDto>> GetAllLanguageForPropertyTranslate()
    {
        List<ResultGetAllLanguageForPropertyTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForPropertyTranslateDto
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForPropertyTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}