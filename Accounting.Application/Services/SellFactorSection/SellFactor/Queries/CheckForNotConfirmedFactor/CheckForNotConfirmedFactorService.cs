using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.CheckForNotConfirmedFactor;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.CheckForNotConfirmedFactor;

public class CheckForNotConfirmedFactorService(IDataBaseContext context) : ICheckForNotConfirmedFactorService
{
    public async Task<(bool IsSuccessful, string? NotConfirmedFactorId)> ExecuteAsync(IEnumerable<Guid> factorIds)
    {
        var factorId = await context.SellFactors
            .Where(x => factorIds.Contains(x.ID))
            .Where(x => x.Confirm != true)
            .Select(x => x.Code)
            .FirstOrDefaultAsync();
        if (factorId is null)
        {
            return (true, null);
        }

        return (false, factorId);
    }
}