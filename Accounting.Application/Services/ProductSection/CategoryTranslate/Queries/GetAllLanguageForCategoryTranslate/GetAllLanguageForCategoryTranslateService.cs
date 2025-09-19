using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Queries.GetAllLanguageForCategoryTranslate;
using Accounting.Application.Services.UserSection.User.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.CategoryTranslate.Queries.GetAllLanguageForCategoryTranslate;

public class GetAllLanguageForCategoryTranslateService : IGetAllLanguageForCategoryTranslateService
{
    private readonly IDataBaseContext _context;

    public GetAllLanguageForCategoryTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllLanguageForCategoryTranslateDto>> GetAllLanguageForCategoryTranslate()
    {
        List<ResultGetAllLanguageForCategoryTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForCategoryTranslateDto
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForCategoryTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}