using Accounting.Application.Services.ProductSection.BrandTranslate.Commands.InsertBrandTranslate;
using Accounting.Application.Services.ProductSection.BrandTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.BrandTranslate.Commands.InsertBrandTranslate;

public interface IInsertBrandTranslateService
{
    ResultDto<ResultInsertBrandTranslateDto> InsertBrandTranslate(NewBrandTranslateFrm reqFrm);
}