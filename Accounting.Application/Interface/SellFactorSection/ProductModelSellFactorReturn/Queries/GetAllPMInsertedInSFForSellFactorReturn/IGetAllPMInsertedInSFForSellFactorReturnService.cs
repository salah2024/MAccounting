using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Forms;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSFForSellFactorReturn;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSFForSellFactorReturn;

public interface IGetAllPMInsertedInSFForSellFactorReturnService
{
    Task<ResultDto<List<ProductModelInsertedInSellFactorForSFRDto>>> GetAllPMInsertedInSFForSellFactorReturn(GetAllPMInsertedInSFForSellFactorReturnFrm request);
}
