using Accounting.Application.Services.UserSection.TaskTranslate.Queries.GetTaskTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.TaskTranslate.Queries.GetTaskTranslateWithId;

public interface IGetTaskTranslateWithIdService
{
    ResultDto<ResultGetTaskTranslateWithIdDto> GetTaskTranslateWithId(RequestGetTaskTranslateWithIdDto reqFrm);
}