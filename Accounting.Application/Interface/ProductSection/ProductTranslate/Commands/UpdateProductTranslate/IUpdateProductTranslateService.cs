using Accounting.Application.Services.ProductSection.ProductTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductTranslate.Commands.UpdateProductTranslate;

public interface IUpdateProductTranslateService
{
    ResultDto UpdateProductTranslate(UpdateProductTranslateFrm reqFrm);
}