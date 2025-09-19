using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Queries.GetCategoryTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.CategoryTranslate.Queries.GetCategoryTranslateWithId;

public class GetCategoryTranslateWithIdService: IGetCategoryTranslateWithIdService
{
    private readonly IDataBaseContext _context;

    public GetCategoryTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetCategoryTranslateWithIdDto> GetCategoryTranslateWithId(RequestGetCategoryTranslateWithIdDto Request)
    {
        ResultGetCategoryTranslateWithIdDto ResultPMT = _context.CategoryTranslates.Where(x => x.ID == Request.CategoryTranslateId)
            .Select(PMT => new ResultGetCategoryTranslateWithIdDto
            {
                Description = PMT.Description,
                Name = PMT.Name,
                LanguageId=PMT.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetCategoryTranslateWithIdDto>
        {
            Data = ResultPMT,
            IsSuccess = true,
            Message = "The record found"
        };
    }

}
public class RequestGetCategoryTranslateWithIdDto
{
    public Guid CategoryTranslateId { get; set; }
}
public class ResultGetCategoryTranslateWithIdDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}