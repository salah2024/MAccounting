using Accounting.Application.Services.ProductSection.PropertyTranslate.Commands.InsertPropertyTranslate;
using Accounting.Application.Services.ProductSection.PropertyTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.PropertyTranslate.Commands.InsertPropertyTranslate;

public interface IInsertPropertyTranslateService
{
    ResultDto<ResultInsertPropertyTranslateDto> InsertPropertyTranslate(NewPropertyTranslateFrm reqFrm);
}