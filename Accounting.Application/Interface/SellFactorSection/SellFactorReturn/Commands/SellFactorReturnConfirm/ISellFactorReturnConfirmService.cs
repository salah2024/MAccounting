using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnConfirm;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnConfirm;

public interface ISellFactorReturnConfirmService
{
    ResultDto SellFactorReturnConfirm(RequestSellFactorReturnConfirmDto reqFrm);
}
