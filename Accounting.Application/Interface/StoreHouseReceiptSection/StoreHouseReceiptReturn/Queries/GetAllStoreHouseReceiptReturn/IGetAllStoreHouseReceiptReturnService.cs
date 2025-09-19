using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllStoreHouseReceiptReturn;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllStoreHouseReceiptReturn;

public interface IGetAllStoreHouseReceiptReturnService
{
    ResultDto<List<ResultGetAllStoreHouseReceiptReturnDto>> GetAllStoreHouseReceiptReturn(RequestGetAllStoreHouseReceiptReturnDto Request);
}
