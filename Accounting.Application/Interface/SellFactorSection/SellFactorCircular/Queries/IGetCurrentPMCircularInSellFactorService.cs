using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentPMCircularInSellFactor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Queries;

public interface IGetCurrentPMCircularInSellFactorService
{
    Task<List<ResultCurrentPMCircularInSellFactorDto>> GetCurrentPMCircularInSellFactor(RequestCurrentPMCircularInSellFactorDto request);
}
