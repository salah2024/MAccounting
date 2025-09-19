using Accounting.Application.Services.StorehouseSection.Storehouse.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StorehouseSection.Storehouse.Commands.UpdateStorehouse;

public interface IUpdateStorehouseService
{
    ResultDto UpdateStorehouse(UpdateStorehouseFrm reqFrm);

}