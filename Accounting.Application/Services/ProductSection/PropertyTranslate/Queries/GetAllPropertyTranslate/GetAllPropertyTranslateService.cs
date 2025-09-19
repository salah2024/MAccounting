using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Queries.GetAllPropertyTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.PropertyTranslate.Queries.GetAllPropertyTranslate;

public class GetAllPropertyTranslateService : IGetAllPropertyTranslateService
{
    private IDataBaseContext _context;

    public GetAllPropertyTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllPropertyTranslateDto>> GetAllPropertyTranslate(RequestGetAllPropertyTranslateDto Request)
    {
        List<ResultGetAllPropertyTranslateDto> lstPMT =
            _context.PropertyTranslates.Where(x => x.PropertyId == Request.PropertyId)
                .Select(PMT => new ResultGetAllPropertyTranslateDto
                {
                    Id = PMT.ID,
                    Description = PMT.Description,
                    Name = PMT.Name,
                    LanguageName=PMT.Language.Name
                }).ToList();

        return new ResultDto<List<ResultGetAllPropertyTranslateDto>>
        {
            IsSuccess = true,
            Data = lstPMT,
            ListCount = lstPMT.Count,
            Message = "The list was returned correctly"
        };
    }
}