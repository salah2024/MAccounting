using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.AreaTranslate.Queries.GetAreaTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.RouteSection.AreaTranslate.Queries.GetAreaTranslateWithId;

public class GetAreaTranslateWithIdService:IGetAreaTranslateWithIdService
{
    private IDataBaseContext _context;

    public GetAreaTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetAreaTranslateWithIdDto> GetAreaTranslateWithId(RequestGetAreaTranslateWithIdDto reqFrm)
    {
        ResultGetAreaTranslateWithIdDto getAreaTranslate = _context.AreaTranslates
            .Where(g => g.ID == reqFrm.AreaTranslateId)
            .Select(item => new ResultGetAreaTranslateWithIdDto()
            {
                Description = item.Description,
                Name = item.Name,
                LanguageId = item.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetAreaTranslateWithIdDto>()
        {
            Data = getAreaTranslate,
            IsSuccess = true,
            Message = "The record found"
        };
    }
}