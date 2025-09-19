using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Queries.GetAllSubPropertyTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.SubPropertyTranslate.Queries.GetAllSubPropertyTranslate;

public class GetAllSubPropertyTranslateService : IGetAllSubPropertyTranslateService
{
    private IDataBaseContext _context;

    public GetAllSubPropertyTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllSubPropertyTranslateDto>> GetAllSubPropertyTranslate(RequestGetAllSubPropertyTranslateDto Request)
    {
        List<ResultGetAllSubPropertyTranslateDto> lstPMT =
            _context.SubPropertyTranslates.Where(x => x.SubPropertyId == Request.SubPropertyId)
                .Select(PMT => new ResultGetAllSubPropertyTranslateDto
                {
                    Id = PMT.ID,
                    Description = PMT.Description,
                    Name = PMT.Name,
                    LanguageName=PMT.Language.Name
                }).ToList();

        return new ResultDto<List<ResultGetAllSubPropertyTranslateDto>>
        {
            IsSuccess = true,
            Data = lstPMT,
            ListCount = lstPMT.Count,
            Message = "The list was returned correctly"
        };
    }
}