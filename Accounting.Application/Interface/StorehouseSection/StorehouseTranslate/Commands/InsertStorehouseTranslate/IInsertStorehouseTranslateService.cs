using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Commands.InsertStorehouseTranslate;
using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Commands.InsertStorehouseTranslate;

public interface IInsertStorehouseTranslateService
{
    ResultDto<ResultInsertStorehouseTranslateDto> InsertStorehouseTranslate(NewStorehouseTranslateFrm reqfrm);
}