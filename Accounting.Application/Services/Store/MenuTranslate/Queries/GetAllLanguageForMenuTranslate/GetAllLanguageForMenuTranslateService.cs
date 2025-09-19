using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.MenuTranslate.Queries.GetAllLanguageForMenuTranslate;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.MenuTranslate.Queries.GetAllLanguageForMenuTranslate;

public class GetAllLanguageForMenuTranslateService : IGetAllLanguageForMenuTranslateService
{
    private readonly IDataBaseContext _context;

    public GetAllLanguageForMenuTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllLanguageForMenuTranslateDto>> GetAllLanguageForMenuTranslate()
    {
        List<ResultGetAllLanguageForMenuTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForMenuTranslateDto
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForMenuTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}