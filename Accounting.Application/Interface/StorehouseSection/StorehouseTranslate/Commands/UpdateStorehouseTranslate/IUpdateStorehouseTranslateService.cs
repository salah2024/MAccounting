using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Commands.UpdateStorehouseTranslate;

public interface IUpdateStorehouseTranslateService
{
    ResultDto UpdateStorehouseTranslate(UpdateStorehouseTranslateFrm reqFrm);
}