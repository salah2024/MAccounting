using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Queries.GetProductModelTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.ProductModelTranslate.Queries.GetProductModelTranslateWithId;

public class GetProductModelTranslateWithIdService: IGetProductModelTranslateWithIdService
{
    private readonly IDataBaseContext _context;

    public GetProductModelTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetProductModelTranslateWithIdDto> GetProductModelTranslateWithId(RequestGetProductModelTranslateWithIdDto Request)
    {
        ResultGetProductModelTranslateWithIdDto ResultPMT = _context.ProductModelTranslates.Where(x => x.ID == Request.ProductModelTranslateId)
            .Select(PMT => new ResultGetProductModelTranslateWithIdDto
            {
                Description = PMT.Description,
                KeyWord = PMT.KeyWord,
                Name = PMT.Name,
                LanguageId=PMT.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetProductModelTranslateWithIdDto>
        {
            Data = ResultPMT,
            IsSuccess = true,
            Message = "The record found"
        };
    }

}
public class RequestGetProductModelTranslateWithIdDto
{
    public Guid ProductModelTranslateId { get; set; }
}
public class ResultGetProductModelTranslateWithIdDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string KeyWord { get; set; }
    public Guid LanguageId { get; set; }
}