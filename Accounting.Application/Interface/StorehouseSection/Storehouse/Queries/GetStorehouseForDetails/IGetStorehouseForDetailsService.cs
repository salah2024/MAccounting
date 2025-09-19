using Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetStorehouseForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetStorehouseForDetails;

public interface IGetStorehouseForDetailsService
{
    ResultDto<ResultStorehouseForDetailsDto> GetStorehouseForDetails(RequestStorehouseForDetailsDto Request);
}