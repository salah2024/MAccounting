using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Queries.GetBaseInfoTranslateWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Queries.GetBaseInfoTranslateWithId;

public class GetBaseInfoTranslateWithIdService: IGetBaseInfoTranslateWithIdService
{
    private readonly IDataBaseContext _context;

    public GetBaseInfoTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetBaseInfoTranslateWithIdDto> GetBaseInfoTranslateWithId(RequestGetBaseInfoTranslateWithIdDto Request)
    {
        ResultGetBaseInfoTranslateWithIdDto ResultPMT = _context.BaseInfoTranslates.Where(x => x.ID == Request.BaseInfoTranslateId)
            .Select(PMT => new ResultGetBaseInfoTranslateWithIdDto
            {
                Description = PMT.Description,
                Name = PMT.Name,
                LanguageId=PMT.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetBaseInfoTranslateWithIdDto>
        {
            Data = ResultPMT,
            IsSuccess = true,
            Message = "The record found"
        };
    }

}
public class RequestGetBaseInfoTranslateWithIdDto
{
    public Guid BaseInfoTranslateId { get; set; }
}
public class ResultGetBaseInfoTranslateWithIdDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}