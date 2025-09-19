using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetBaseInfoTypeTranslateWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetBaseInfoTypeTranslateWithId;

public class GetBaseInfoTypeTranslateWithIdService: IGetBaseInfoTypeTranslateWithIdService
{
    private readonly IDataBaseContext _context;

    public GetBaseInfoTypeTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultGetBaseInfoTypeTranslateWithIdDto> GetBaseInfoTypeTranslateWithId(RequestGetBaseInfoTypeTranslateWithIdDto Request)
    {
        ResultGetBaseInfoTypeTranslateWithIdDto ResultPMT = _context.BaseInfoTypeTranslates.Where(x => x.ID == Request.BaseInfoTypeTranslateId)
            .Select(PMT => new ResultGetBaseInfoTypeTranslateWithIdDto
            {
                Description = PMT.Description,
                Name = PMT.Name,
                LanguageId=PMT.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetBaseInfoTypeTranslateWithIdDto>
        {
            Data = ResultPMT,
            IsSuccess = true,
            Message = "The record found"
        };
    }

}