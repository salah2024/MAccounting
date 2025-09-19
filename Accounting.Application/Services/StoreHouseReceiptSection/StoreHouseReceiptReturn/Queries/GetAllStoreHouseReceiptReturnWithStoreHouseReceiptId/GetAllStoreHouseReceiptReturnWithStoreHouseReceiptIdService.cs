using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllStoreHouseReceiptReturnWithStoreHouseReceiptId;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Queries.GetAllSellFactorReturnWithSellFactorId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Stimulsoft.Blockly.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Queries.GetAllStoreHouseReceiptReturnWithStoreHouseReceiptId;

public class GetAllStoreHouseReceiptReturnWithStoreHouseReceiptIdService(IDataBaseContext context) : IGetAllStoreHouseReceiptReturnWithStoreHouseReceiptIdService
{
    private readonly IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResultGetAllStoreHouseReceiptReturnWithStoreHouseReceiptIdDto>>>
        GetAllStoreHouseReceiptReturnWithStoreHouseReceiptId(RequestGetAllStoreHouseReceiptReturnWithStoreHouseReceiptIdDto Request)
    {
        List<ResultGetAllStoreHouseReceiptReturnWithStoreHouseReceiptIdDto> StoreHouseReceiptReturn =
            await _context.StoreHouseReceiptReturns.Include(x => x.storeHouseReceipt).ThenInclude(x => x.UserInfo).Where(x => x.StoreHouseReceiptId == Request.StoreHouseReceiptId)
            .Select(x => new ResultGetAllStoreHouseReceiptReturnWithStoreHouseReceiptIdDto
            {
                Id = x.ID,
                StoreHouseReceiptCode = x.storeHouseReceipt.Code,
                UserName = x.storeHouseReceipt.UserInfo != null ? x.storeHouseReceipt.UserInfo.FirstName + " - " + x.storeHouseReceipt.UserInfo.LastName : "",
                StoreHouseReceiptDate = x.storeHouseReceipt.ReceiptDate,
                Confirm = x.Confirm,
            }).ToListAsync();

        string strMessage = ConstantKeys.ListMessageCorrectly;
        return new ResultDto<List<ResultGetAllStoreHouseReceiptReturnWithStoreHouseReceiptIdDto>>()
        {
            Data = StoreHouseReceiptReturn,
            IsSuccess = true,
            Message = strMessage,
        };
    }
}
