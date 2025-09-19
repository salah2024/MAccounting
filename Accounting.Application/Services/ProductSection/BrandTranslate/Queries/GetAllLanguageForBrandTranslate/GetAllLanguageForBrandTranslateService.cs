using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Queries.GetAllLanguageForBrandTranslate;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.BrandTranslate.Queries.GetAllLanguageForBrandTranslate;

public class GetAllLanguageForBrandTranslateService : IGetAllLanguageForBrandTranslateService
{
    private readonly IDataBaseContext _context;

    public GetAllLanguageForBrandTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllLanguageForBrandTranslateDto>> GetAllLanguageForBrandTranslate()
    {
        List<ResultGetAllLanguageForBrandTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForBrandTranslateDto
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForBrandTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}