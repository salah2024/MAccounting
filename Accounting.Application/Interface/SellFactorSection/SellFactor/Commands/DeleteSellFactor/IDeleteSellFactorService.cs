using Accounting.Application.Services.SellFactorSection.SellFactor.Commands.DeleteSellFactor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.DeleteSellFactor;

public interface IDeleteSellFactorService
{
    Task<ResultDto> DeleteSellFactor(RequestDeleteSellFactorDto request);
}