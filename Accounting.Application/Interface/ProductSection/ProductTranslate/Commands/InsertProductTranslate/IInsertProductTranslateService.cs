using Accounting.Application.Services.ProductSection.ProductTranslate.Commands.InsertProductTranslate;
using Accounting.Application.Services.ProductSection.ProductTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductTranslate.Commands.InsertProductTranslate;

public interface IInsertProductTranslateService
{
    ResultDto<ResultInsertProductTranslateDto> InsertProductTranslate(NewProductTranslateFrm reqFrm);
}