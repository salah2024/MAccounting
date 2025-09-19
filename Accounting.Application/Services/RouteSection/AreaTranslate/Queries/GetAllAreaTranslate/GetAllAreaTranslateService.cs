using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.AreaTranslate.Queries.GetAllAreaTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.RouteSection.AreaTranslate.Queries.GetAllAreaTranslate;

public class GetAllAreaTranslateService: IGetAllAreaTranslateService
{
    private IDataBaseContext _context;

    public GetAllAreaTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllAreaTranslateDto>> GetAllAreaTranslates(RequestGetAllAreaTranslateDto reqFrm)
    {
        List<ResultGetAllAreaTranslateDto> lstGetAllAreaTranslate = _context.AreaTranslates
            .Where(g => g.AreaId == reqFrm.AreaId)
            .Select(item => new ResultGetAllAreaTranslateDto()
            {
                Id = item.ID,
                Description = item.Description,
                Name = item.Name,
                LanguageName = item.Language.Name
            }).ToList();
        return new ResultDto<List<ResultGetAllAreaTranslateDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = lstGetAllAreaTranslate,
            ListCount = lstGetAllAreaTranslate.Count
        };
    }
}