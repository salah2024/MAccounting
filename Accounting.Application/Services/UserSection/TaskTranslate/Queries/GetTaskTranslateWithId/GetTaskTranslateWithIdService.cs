using Accounting.Application.Interface.UserSection.TaskTranslate.Queries.GetTaskTranslateWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.TaskTranslate.Queries.GetTaskTranslateWithId;

public class GetTaskTranslateWithIdService: IGetTaskTranslateWithIdService
{
    private IDataBaseContext _context;

    public GetTaskTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetTaskTranslateWithIdDto> GetTaskTranslateWithId(RequestGetTaskTranslateWithIdDto reqFrm)
    {
        ResultGetTaskTranslateWithIdDto getTaskTranslate = _context.TaskTranslates
            .Where(g => g.ID == reqFrm.TaskTranslateId)
            .Select(item => new ResultGetTaskTranslateWithIdDto()
            {
                Description = item.Description,
                Name = item.Name,
                LanguageId = item.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetTaskTranslateWithIdDto>()
        {
            Data = getTaskTranslate,
            IsSuccess = true,
            Message = "The record found"
        };
    }
}