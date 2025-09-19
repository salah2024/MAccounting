using Accounting.Application.Services.ProductSection.ProductModelTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModelTranslate.Commands.UpdateProductModelTranslate;

public interface IUpdateProductModelTranslateService
{
    ResultDto UpdateProductModelTranslate(UpdateProductModelTranslateFrm reqFrm);
}