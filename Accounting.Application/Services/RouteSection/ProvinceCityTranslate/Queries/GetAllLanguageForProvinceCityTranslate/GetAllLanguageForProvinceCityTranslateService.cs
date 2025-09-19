using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Queries.GetAllLanguageForProvinceCityTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Queries.GetAllLanguageForProvinceCityTranslate;



public class GetAllLanguageForProvinceCityTranslateService: IGetAllLanguageForProvinceCityTranslateService
{
    private IDataBaseContext _context;

    public GetAllLanguageForProvinceCityTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllLanguageForProvinceCityTranslateDto>> GetAllLanguageForProvinceCityTranslate()
    {
        List<ResultGetAllLanguageForProvinceCityTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForProvinceCityTranslateDto()
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForProvinceCityTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}