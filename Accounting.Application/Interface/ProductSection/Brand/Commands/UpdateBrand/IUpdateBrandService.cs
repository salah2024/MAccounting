using Accounting.Application.Services.ProductSection.Brand.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Brand.Commands.UpdateBrand;

public interface IUpdateBrandService
{
    ResultDto UpdateBrand(UpdateBrandFrm reqFrm);
}