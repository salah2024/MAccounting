using Accounting.Application.Services.SellFactorSection.SellFactorCircular.Commands;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.SellFactorSection.SellFactorCircular.Commands;

public interface IDeletePMStockInPMStockGiftService
{
    Task<ResultDto> DeletePMStockInPMStockGift(RequestDeletePMStockInPMStockGiftDto request);
}
