using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Queries.GetBrandTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.BrandTranslate.Queries.GetBrandTranslateWithId;

public class GetBrandTranslateWithIdService: IGetBrandTranslateWithIdService
{
    private readonly IDataBaseContext _context;

    public GetBrandTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetBrandTranslateWithIdDto> GetBrandTranslateWithId(RequestGetBrandTranslateWithIdDto Request)
    {
        ResultGetBrandTranslateWithIdDto ResultPMT = _context.BrandTranslates.Where(x => x.ID == Request.BrandTranslateId)
            .Select(PMT => new ResultGetBrandTranslateWithIdDto
            {
                Description = PMT.Description,
                Name = PMT.Name,
                LanguageId=PMT.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetBrandTranslateWithIdDto>
        {
            Data = ResultPMT,
            IsSuccess = true,
            Message = "The record found"
        };
    }

}
public class RequestGetBrandTranslateWithIdDto
{
    public Guid BrandTranslateId { get; set; }
}
public class ResultGetBrandTranslateWithIdDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}