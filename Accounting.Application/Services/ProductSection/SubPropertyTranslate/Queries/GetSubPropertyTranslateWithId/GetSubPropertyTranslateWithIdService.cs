using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Queries.GetSubPropertyTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.SubPropertyTranslate.Queries.GetSubPropertyTranslateWithId;

public class GetSubPropertyTranslateWithIdService: IGetSubPropertyTranslateWithIdService
{
    private readonly IDataBaseContext _context;

    public GetSubPropertyTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetSubPropertyTranslateWithIdDto> GetSubPropertyTranslateWithId(RequestGetSubPropertyTranslateWithIdDto Request)
    {
        ResultGetSubPropertyTranslateWithIdDto ResultPMT = _context.SubPropertyTranslates.Where(x => x.ID == Request.SubPropertyTranslateId)
            .Select(PMT => new ResultGetSubPropertyTranslateWithIdDto
            {
                Description = PMT.Description,
                Name = PMT.Name,
                LanguageId = PMT.LanguageId,
            }).FirstOrDefault();
        return new ResultDto<ResultGetSubPropertyTranslateWithIdDto>
        {
            Data = ResultPMT,
            IsSuccess = true,
            Message = "The record found"
        };
    }

}
public class RequestGetSubPropertyTranslateWithIdDto
{
    public Guid SubPropertyTranslateId { get; set; }
}
public class ResultGetSubPropertyTranslateWithIdDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}