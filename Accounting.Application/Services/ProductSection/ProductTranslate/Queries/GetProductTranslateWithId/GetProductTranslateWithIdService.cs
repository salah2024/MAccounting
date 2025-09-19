using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Queries.GetProductTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.ProductTranslate.Queries.GetProductTranslateWithId;

public class GetProductTranslateWithIdService: IGetProductTranslateWithIdService
{
    private readonly IDataBaseContext _context;

    public GetProductTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetProductTranslateWithIdDto> GetProductTranslateWithId(RequestGetProductTranslateWithIdDto Request)
    {
        ResultGetProductTranslateWithIdDto ResultPMT = _context.ProductTranslates.Where(x => x.ID == Request.ProductTranslateId)
            .Select(PMT => new ResultGetProductTranslateWithIdDto
            {
                Description = PMT.Description,
                Name = PMT.Name,
                LanguageId=PMT.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetProductTranslateWithIdDto>
        {
            Data = ResultPMT,
            IsSuccess = true,
            Message = "The record found"
        };
    }

}
public class RequestGetProductTranslateWithIdDto
{
    public Guid ProductTranslateId { get; set; }
}
public class ResultGetProductTranslateWithIdDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}