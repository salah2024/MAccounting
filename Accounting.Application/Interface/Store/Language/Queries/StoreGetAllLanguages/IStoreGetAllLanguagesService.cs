using Accounting.Application.Services.Store.Language.Queries.StoreGetAllLanguages;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Language.Queries.StoreGetAllLanguages;

public interface IStoreGetAllLanguagesService
{
    ResultDto<List<ResultGetAllLanguagesForStoreDto>> StoreGetAllLanguages();
}