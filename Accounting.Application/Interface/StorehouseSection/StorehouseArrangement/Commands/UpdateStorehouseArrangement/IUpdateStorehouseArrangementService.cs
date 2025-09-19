using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Forms.UpdateStorehouseArrangement;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Commands.UpdateStorehouseArrangement;

public interface IUpdateStorehouseArrangementService
{
    ResultDto UpdateStorehouseArrangement(UpdateStorehouseArrangementFrm reqFrm);
}