using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnReject;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnReject;

public interface ISellFactorReturnRejectService
{
    ResultDto SellFactorReturnReject(RequestSellFactorReturnRejectDto reqFrm);
}
