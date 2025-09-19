using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.DeleteStoreHouseReceiptReturn;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.DeleteStoreHouseReceiptReturn;

public interface IDeleteStoreHouseReceiptReturnService
{
    ResultDto DeleteStoreHouseReceiptReturn(RequestDeleteStoreHouseReceiptReturnDto request);
}
