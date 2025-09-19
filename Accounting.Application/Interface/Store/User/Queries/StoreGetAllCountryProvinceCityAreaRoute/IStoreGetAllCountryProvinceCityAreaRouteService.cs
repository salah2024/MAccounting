using Accounting.Application.Services.Store.User.Queries.StoreGetAllCountryProvinceCityAreaRoute;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.User.Queries.StoreGetAllCountryProvinceCityAreaRoute;

public interface IStoreGetAllCountryProvinceCityAreaRouteService
{
    ResultDto<List<ResultFinalStoreGetAllCountryProvinceCityAreaRouteDto>> GetAllCountryProvinceCityAreaRoute();
}