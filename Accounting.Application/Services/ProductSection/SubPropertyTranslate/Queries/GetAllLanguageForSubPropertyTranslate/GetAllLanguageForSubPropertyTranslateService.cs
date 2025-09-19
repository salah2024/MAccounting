using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Queries.GetAllLanguageForSubPropertyTranslate;
using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.SubPropertyTranslate.Queries.GetAllLanguageForSubPropertyTranslate;



public class GetAllLanguageForSubPropertyTranslateService : IGetAllLanguageForSubPropertyTranslateService
{
    private readonly IDataBaseContext _context;

    public GetAllLanguageForSubPropertyTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllLanguageForSubPropertyTranslateDto>> GetAllLanguageForSubPropertyTranslate()
    {
        List<ResultGetAllLanguageForSubPropertyTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForSubPropertyTranslateDto
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForSubPropertyTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}