using Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguageForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguageForDetails;

public interface IGetAllLanguageForDetailsService
{
    public ResultDto<List<ResultGetAllLanguageForDetailsDto>> GetAllLanguageForDetails(RequestGetAllLanguageForDetailsDto request);
}