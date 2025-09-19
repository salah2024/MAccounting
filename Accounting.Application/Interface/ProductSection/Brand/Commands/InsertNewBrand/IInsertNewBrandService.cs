using Accounting.Application.Services.ProductSection.Brand.Commands.InsertNewBrand;
using Accounting.Application.Services.ProductSection.Brand.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Brand.Commands.InsertNewBrand;

public interface IInsertNewBrandService
{
    ResultDto<ResultInsertNewBrandDto> InsertNewBrand(NewBrandFrm reqFrm);
}