using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Queries.GetMenuTranslateWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.MenuTranslate.Queries.GetMenuTranslateWithId;

public class GetMenuTranslateWithIdService: IGetMenuTranslateWithIdService
{
    private readonly IDataBaseContext _context;

    public GetMenuTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetMenuTranslateWithIdDto> GetMenuTranslateWithId(RequestGetMenuTranslateWithIdDto Request)
    {
        ResultGetMenuTranslateWithIdDto ResultPMT = _context.MenuTranslates.Where(x => x.ID == Request.MenuTranslateId)
            .Select(PMT => new ResultGetMenuTranslateWithIdDto
            {
                Name = PMT.Name,
                LanguageId=PMT.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetMenuTranslateWithIdDto>
        {
            Data = ResultPMT,
            IsSuccess = true,
            Message = "The record found"
        };
    }

}
public class RequestGetMenuTranslateWithIdDto
{
    public Guid MenuTranslateId { get; set; }
}
public class ResultGetMenuTranslateWithIdDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}