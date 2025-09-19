using Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetAllStorehouse;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetAllStorehouse;

public interface IGetAllStorehouseService
{
    ResultDto<List<ResultGetAllStorehouseDto>> GetAllStorehouse(RequestGetAllStorehouseDto Request,ResultGetTokenDto resultGetTokenDto);
}