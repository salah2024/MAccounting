using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Forms;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.SellFactorSection.ProductModelSellFactorReturn.Commands.InsertNewProductModelSellFactorReturn;

public interface IInsertNewProductModelSellFactorReturnService
{
    Task<ResultDto> InsertNewProductModelSellFactorReturn(InsertNewProductModelSellFactorReturnFrm request);
}
