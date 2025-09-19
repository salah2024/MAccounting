using Accounting.Application.Services.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactorTemp;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactor;

public interface IConfirmSellFactorTempService
{
    Task<ResultDto<ResultConfirmSellFactorTempDto>> ConfirmSellFactorTemp(RequestConfirmSellFactorTempDto reqFrm);
}