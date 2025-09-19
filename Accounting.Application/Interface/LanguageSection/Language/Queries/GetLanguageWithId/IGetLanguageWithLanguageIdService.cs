using Accounting.Application.Services.LanguageSection.Language.Queries.GetLanguageWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.LanguageSection.Language.Queries.GetlanguageWithId;

public interface IGetLanguageWithLanguageIdService
{
    ResultDto<ResultGetLanguageWithIdDto> GetLanguageWithLanguageId(RequestGetLanguageWithIdDto request);
}