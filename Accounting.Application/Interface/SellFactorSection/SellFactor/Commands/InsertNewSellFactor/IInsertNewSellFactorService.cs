using Accounting.Application.Services.SellFactorSection.SellFactor.Commands.InsertNewSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.InsertNewSellFactor;

public interface IInsertNewSellFactorService
{
    ResultDto<ResultInsertNewSellFactorDto> InsertNewSellFactor(InsertNewSellFactorFrm request);
}