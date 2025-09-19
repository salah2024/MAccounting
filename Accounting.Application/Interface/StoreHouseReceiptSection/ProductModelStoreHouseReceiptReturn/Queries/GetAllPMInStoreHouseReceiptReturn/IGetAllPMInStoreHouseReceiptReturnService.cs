using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInStoreHouseReceiptReturn;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInStoreHouseReceiptReturn;

public interface IGetAllPMInStoreHouseReceiptReturnService
{
    Task<ResultDto<List<ResultGetAllPMInStoreHouseReceiptReturnDto>>> GetAllPMInStoreHouseReceiptReturn(RequestGetAllPMInStoreHouseReceiptReturnDto request);
}
