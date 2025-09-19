using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Queries.GetProvinceCityTranslateWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Queries.GetProvinceCityTranslateWithId;

public class GetProvinceCityTranslateWithIdService: IGetProvinceCityTranslateWithIdService
{
    private IDataBaseContext _context;

    public GetProvinceCityTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetProvinceCityTranslateWithIdDto> GetProvinceCityTranslateWithId(RequestGetProvinceCityTranslateWithIdDto reqFrm)
    {
        ResultGetProvinceCityTranslateWithIdDto getProvinceCityTranslate = _context.ProvinceCityTranslates
            .Where(g => g.ID == reqFrm.ProvinceCityTranslateId)
            .Select(item => new ResultGetProvinceCityTranslateWithIdDto()
            {
                Description = item.Description,
                Name = item.Name,
                LanguageId = item.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetProvinceCityTranslateWithIdDto>()
        {
            Data = getProvinceCityTranslate,
            IsSuccess = true,
            Message = "The record found"
        };
    }
}