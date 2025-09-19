using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Commands.UpdateProductModelSellFactor;



public interface IUpdateProductModelSellFactorService
{
    Task<ResultDto> UpdateProductModelSellFactor(UpdateProductModelSellFactorFrm request);
}