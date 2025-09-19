using Accounting.Application.Services.UserSection.TaskTranslate.Queries.GetAllLanguageForTaskTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.TaskTranslate.Queries.GetAllLanguageForTaskTranslate;

public interface IGetAllLanguageForTaskTranslateService
{
    ResultDto<List<ResultGetAllLanguageForTaskTranslateDro>> GetAllLanguageForTaskTranslate();
}