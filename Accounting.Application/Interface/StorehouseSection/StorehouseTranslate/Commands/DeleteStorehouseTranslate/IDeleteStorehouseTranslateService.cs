using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Commands.DeleteStorehouseTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Commands.DeleteStorehouseTranslate;

public interface IDeleteStorehouseTranslateService
{
    ResultDto DeleteStorehouseTranslate(RequestDeleteStorehouseTranslateDto reqFrm);
}