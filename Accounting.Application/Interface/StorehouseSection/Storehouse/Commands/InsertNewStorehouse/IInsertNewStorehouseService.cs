using Accounting.Application.Services.StorehouseSection.Storehouse.Commands.InsertNewStorehouse;
using Accounting.Application.Services.StorehouseSection.Storehouse.Forms.InsertNewStorehouse;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StorehouseSection.Storehouse.Commands.InsertNewStorehouse;

public interface IInsertNewStorehouseService
{
    ResultDto<ResultInsertNewStorehouseDto> InsertNewStorehouse(NewStorehouseFrm request);
}