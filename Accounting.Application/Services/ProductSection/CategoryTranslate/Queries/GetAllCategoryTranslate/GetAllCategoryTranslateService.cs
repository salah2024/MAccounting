using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Queries.GetAllCategoryTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.CategoryTranslate.Queries.GetAllCategoryTranslate;

public class GetAllCategoryTranslateService : IGetAllCategoryTranslateService
{
    private IDataBaseContext _context;

    public GetAllCategoryTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllCategoryTranslateDto>> GetAllCategoryTranslate(RequestGetAllCategoryTranslateDto Request)
    {
        List<ResultGetAllCategoryTranslateDto> lstPMT =
            _context.CategoryTranslates.Where(x => x.CategoryId == Request.CategoryId)
                .Select(PMT => new ResultGetAllCategoryTranslateDto
                {
                    Id = PMT.ID,
                    Description = PMT.Description,
                    Name = PMT.Name,
                    LanguageName=PMT.Language.Name
                }).ToList();

        return new ResultDto<List<ResultGetAllCategoryTranslateDto>>
        {
            IsSuccess = true,
            Data = lstPMT,
            ListCount = lstPMT.Count,
            Message = "The list was returned correctly"
        };
    }
}