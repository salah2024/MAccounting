using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.GetCurrentCircularForSellFactor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Queries;

public interface IGetCurrentCircularForSellFactorService
{
    Task<List<ResultCurrentCircularForSellFactorDto>> GetCurrentCircularForSellFactor(RequestCurrentCircularForSellFactorDto request);
}
