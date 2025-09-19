using Accounting.Application.Services.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactor;

public interface IConfirmSellFactorService
{
    ResultDto ConfirmSellFactor(RequestConfirmSellFactorDto reqFrm);
}