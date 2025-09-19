using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.DeleteSellFactorReturn;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Commands.DeleteSellFactorReturn;

public interface IDeleteSellFactorReturnService
{
    ResultDto DeleteSellFactorReturn(RequestDeleteSellFactorReturnDto request);
}
