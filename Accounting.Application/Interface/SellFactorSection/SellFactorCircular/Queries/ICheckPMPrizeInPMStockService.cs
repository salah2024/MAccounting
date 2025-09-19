using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Queries.CheckPMPrizeInPMStock;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Queries;

public interface ICheckPMPrizeInPMStockService
{
    Task<ResultDto<List<ResultCheckPMPrizeInPMStock>>> CheckPMPrizeInPMStock(RequestCheckPMPrizeInPMStock Request);
}
