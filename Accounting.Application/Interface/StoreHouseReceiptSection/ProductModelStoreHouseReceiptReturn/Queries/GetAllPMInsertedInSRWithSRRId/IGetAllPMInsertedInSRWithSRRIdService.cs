using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Forms;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInsertedInSRWithSRRId;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInsertedInSRWithSRRId;

public interface IGetAllPMInsertedInSRWithSRRIdService
{
    Task<ResultDto<ResultGetSRRInSRWithSRRIdDto>>
        GetAllPMInsertedInSRWithSRRId(GetAllPMInsertedInSRWithSRRIdFrm request);
}
