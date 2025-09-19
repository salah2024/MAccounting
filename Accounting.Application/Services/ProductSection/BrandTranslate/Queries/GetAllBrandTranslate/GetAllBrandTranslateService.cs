using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Queries.GetAllBrandTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.BrandTranslate.Queries.GetAllBrandTranslate;

public class GetAllBrandTranslateService : IGetAllBrandTranslateService
{
    private IDataBaseContext _context;

    public GetAllBrandTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllBrandTranslateDto>> GetAllBrandTranslate(RequestGetAllBrandTranslateDto Request)
    {
        List<ResultGetAllBrandTranslateDto> lstPMT =
            _context.BrandTranslates.Where(x => x.BrandId == Request.CategoryId)
                .Select(PMT => new ResultGetAllBrandTranslateDto
                {
                    Id = PMT.ID,
                    Description = PMT.Description,
                    Name = PMT.Name,
                    LanguageName=PMT.Language.Name
                }).ToList();

        return new ResultDto<List<ResultGetAllBrandTranslateDto>>
        {
            IsSuccess = true,
            Data = lstPMT,
            ListCount = lstPMT.Count,
            Message = "The list was returned correctly"
        };
    }
}