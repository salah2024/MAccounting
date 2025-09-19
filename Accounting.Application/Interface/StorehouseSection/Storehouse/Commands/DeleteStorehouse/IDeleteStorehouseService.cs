using Accounting.Application.Services.StorehouseSection.Storehouse.Commands.DeleteStorehouse;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StorehouseSection.Storehouse.Commands.DeleteStorehouse;

public interface IDeleteStorehouseService
{
    ResultDto DeleteStorehouse(RequestDeleteStorehouseDto request);
}