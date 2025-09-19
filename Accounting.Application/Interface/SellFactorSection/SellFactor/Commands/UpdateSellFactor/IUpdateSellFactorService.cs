using Accounting.Application.Services.SellFactorSection.SellFactor.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.UpdateSellFactor;

public interface IUpdateSellFactorService
{
    Task<ResultDto> ExecuteAsync(UpdateSellFactorFrm request,bool IsTemp);
}