using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Queries.GetAllProvinceCityTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Queries.GetAllProvinceCityTranslate;

public class GetAllProvinceCityTranslateService: IGetAllProvinceCityTranslateService
{
    private IDataBaseContext _context;

    public GetAllProvinceCityTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllProvinceCityTranslateDto>> GetAllProvinceCityTranslates(RequestGetAllProvinceCityTranslateDto reqFrm)
    {
        List<ResultGetAllProvinceCityTranslateDto> lstGetAllProvinceCityTranslate = _context.ProvinceCityTranslates
            .Where(g => g.ProvinceCityId == reqFrm.ProvinceCityId)
            .Select(item => new ResultGetAllProvinceCityTranslateDto()
            {
                Id = item.ID,
                Description = item.Description,
                Name = item.Name,
                LanguageName = item.Language.Name
            }).ToList();
        return new ResultDto<List<ResultGetAllProvinceCityTranslateDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = lstGetAllProvinceCityTranslate,
            ListCount = lstGetAllProvinceCityTranslate.Count
        };
    }
}