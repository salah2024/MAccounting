using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Queries.GetPropertyTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.PropertyTranslate.Queries.GetPropertyTranslateWithId;

public class GetPropertyTranslateWithIdService: IGetPropertyTranslateWithIdService
{
    private readonly IDataBaseContext _context;

    public GetPropertyTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetPropertyTranslateWithIdDto> GetPropertyTranslateWithId(RequestGetPropertyTranslateWithIdDto Request)
    {
        ResultGetPropertyTranslateWithIdDto ResultPMT = _context.PropertyTranslates.Where(x => x.ID == Request.PropertyTranslateId)
            .Select(PMT => new ResultGetPropertyTranslateWithIdDto
            {
                Description = PMT.Description,
                Name = PMT.Name,
                LanguageId=PMT.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetPropertyTranslateWithIdDto>
        {
            Data = ResultPMT,
            IsSuccess = true,
            Message = "The record found"
        };
    }

}
public class RequestGetPropertyTranslateWithIdDto
{
    public Guid PropertyTranslateId { get; set; }
}
public class ResultGetPropertyTranslateWithIdDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}