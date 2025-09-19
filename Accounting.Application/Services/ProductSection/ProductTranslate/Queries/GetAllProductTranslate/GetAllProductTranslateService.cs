using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Queries.GetAllProductTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.ProductTranslate.Queries.GetAllProductTranslate;

public class GetAllProductTranslateService : IGetAllProductTranslateService
{
    private IDataBaseContext _context;

    public GetAllProductTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllProductTranslateDto>> GetAllProductTranslate(RequestGetAllProductTranslateDto Request)
    {
        List<ResultGetAllProductTranslateDto> lstPMT =
            _context.ProductTranslates.Where(x => x.ProductId == Request.ProductId)
                .Select(PMT => new ResultGetAllProductTranslateDto
                {
                    Id = PMT.ID,
                    Description = PMT.Description,
                    Name = PMT.Name,
                    LanguageName=PMT.Language.Name
                }).ToList();

        return new ResultDto<List<ResultGetAllProductTranslateDto>>
        {
            IsSuccess = true,
            Data = lstPMT,
            ListCount = lstPMT.Count,
            Message = "The list was returned correctly"
        };
    }
}