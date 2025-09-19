using Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Commands;
using Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;

public interface ICircularInSellFactorFacad
{
    IGetCurrentPMCircularInSellFactorService getCurrentPMCircularInSellFactorService { get; }
    IGetCurrentCircularForSellFactorService getCurrentCircularForSellFactorService { get; }
    ICheckPMPrizeInPMStockService checkPMPrizeInPMStockService { get; }
    IInsertPMStockInPMStockGiftService insertPMStockInPMStockGiftService { get; }
    IGetAllPMStockInPMStockGiftService getAllPMStockInPMStockGiftService { get; }
    IDeletePMStockInPMStockGiftService deletePMStockInPMStockGiftService { get; }
}
