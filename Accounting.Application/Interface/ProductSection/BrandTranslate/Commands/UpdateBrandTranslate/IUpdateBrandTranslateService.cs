using Accounting.Application.Services.ProductSection.BrandTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.BrandTranslate.Commands.UpdateBrandTranslate;

public interface IUpdateBrandTranslateService
{
    ResultDto UpdateBrandTranslate(UpdateBrandTranslateFrm reqFrm);
}