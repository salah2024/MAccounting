using Accounting.Application.Services.UserSection.TaskTranslate.Commands.DeleteTaskTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.TaskTranslate.Commands.DeleteTaskTranslate;

public interface IDeleteTaskTranslateService
{
    ResultDto DeleteTaskTranslate(RequestDeleteTaskTranslateDto reqFrm);
}