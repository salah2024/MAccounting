using Accounting.Application.Dtos;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetConfirmedFactorsForOutgoingRemittance;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetConfirmedFactorsForOutgoingRemittance;

/// <summary>
/// گرفتن فاکتور هایی تایی شده برای حواله خروج
/// </summary>
public interface IGetConfirmedFactorsForOutgoingRemittanceService
{
    Task<GetConfirmedFactorForOutgoingRemittanceDto> ExecuteAsync(RequestOutgoingRemittanceDto request);
}
