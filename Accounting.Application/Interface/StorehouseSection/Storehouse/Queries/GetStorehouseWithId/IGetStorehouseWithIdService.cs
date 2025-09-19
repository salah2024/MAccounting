using Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetStorehouseWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetStorehouseWithId;

public interface IGetStorehouseWithIdService
{
    ResultDto<ResultGetStorehouseWithIdDto> GetStorehouseWithId(RequestGetStorehouseWithIdDto Request);
}