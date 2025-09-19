using Accounting.Application.Services.UserSection.TaskTranslate.Queries.GetAllTaskTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.TaskTranslate.Queries.GetAllTaskTranslate;

public interface IGetAllTaskTranslateService
{
    ResultDto<List<ResultGetAllTaskTranslateDto>> GetAllTaskTranslates(RequestGetAllTaskTranslateDto reqFrm);
}