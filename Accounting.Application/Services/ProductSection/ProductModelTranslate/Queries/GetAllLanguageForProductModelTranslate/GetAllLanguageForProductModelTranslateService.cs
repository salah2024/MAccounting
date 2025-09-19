using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Queries.GetAllLanguageForProductModelTranslate;
using Accounting.Application.Services.UserSection.User.Queries.GetAllLanguageForUserInsert;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.User.Queries.GetAllLanguageForProductModelTranslate;

public class GetAllLanguageForProductModelTranslateService : IGetAllLanguageForProductModelTranslateService
{
    private readonly IDataBaseContext _context;

    public GetAllLanguageForProductModelTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllLanguageForProductModelTranslateDto>> GetAllLanguageForProductModelTranslate()
    {
        List<ResultGetAllLanguageForProductModelTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForProductModelTranslateDto
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForProductModelTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}