using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Commands.InsertSubPropertyTranslate;
using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Commands.InsertSubPropertyTranslate;

public interface IInsertSubPropertyTranslateService
{
    ResultDto<ResultInsertSubPropertyTranslateDto> InsertSubPropertyTranslate(NewSubPropertyTranslateFrm reqFrm);
}