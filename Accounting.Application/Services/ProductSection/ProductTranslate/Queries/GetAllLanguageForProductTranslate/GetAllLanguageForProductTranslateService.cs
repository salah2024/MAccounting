using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Queries.GetAllLanguageForProductTranslate;
using Accounting.Application.Services.ProductSection.ProductTranslate.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.ProductTranslate.Queries.GetAllLanguageForProductTranslate;

public class GetAllLanguageForProductTranslateService : IGetAllLanguageForProductTranslateService
{
    private readonly IDataBaseContext _context;

    public GetAllLanguageForProductTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllLanguageForProductTranslateDto>> GetAllLanguageForProductTranslate()
    {
        List<ResultGetAllLanguageForProductTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForProductTranslateDto
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForProductTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}