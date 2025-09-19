using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Forms;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Commands.InsertNewProductModelStoreHouseReceiptReturn;

public interface IInsertNewProductModelStoreHouseReceiptReturnService
{
    Task<ResultDto> InsertNewProductModelStoreHouseReceiptReturn(InsertNewProductModelStoreHouseReceiptReturnFrm request);
}
