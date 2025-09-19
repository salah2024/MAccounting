using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertNewStoreHouseReceiptTemp;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertNewStoreHouseReceiptTemp;

public class InsertNewStoreHouseReceiptTempService(
    IDataBaseContext context,
    IDateTimeService dateTimeService,
    IHttpContextAccessor httpContextAccessor)
    : IInsertNewStoreHouseReceiptTempService
{
    private readonly Guid gCurrentUserId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();

    private async Task<string> GenerateCode()
    {
        var result = 1.ToString("D6");
        var lastCode = await context.StoreHouseReceipts.OrderByDescending(x => x.InsertDateTime)
            .Select(x => x.Code)
            .FirstOrDefaultAsync();

        if (lastCode != null)
        {
            // استخراج بخش عددی از فاکتور
            var lastNumber = int.Parse(lastCode);

            // افزایش عدد
            var nextNumber = lastNumber + 1;

            result = nextNumber.ToString("D6");
        }

        return result;
    }

    public async Task<ResultDto<ResultInsertNewStoreHouseReceiptTempDto>> InsertNewStoreHouseReceiptTemp()//ResultGetTokenDto resultGetTokenDto)
    {
        var strCode = await GenerateCode();

        //پیش فرض های درج فاکتور
        List<clsBaseInfo> lstBaseInfoAll = context.BaseInfos.Include(x => x.BaseInfoType).ToList();


        clsBaseInfo? BIStoreHouseReceiptType = lstBaseInfoAll.Where(x => x.Name.ToLower() == "normal" && x.BaseInfoType.Name.ToLower() == "storehousereceipttype").FirstOrDefault();
        Guid StoreHouseReceiptTypeId = new Guid();
        if (BIStoreHouseReceiptType != null)
            StoreHouseReceiptTypeId = BIStoreHouseReceiptType.ID;

        clsBaseInfo? BIStoreHouseReceiptPayingType = lstBaseInfoAll.Where(x => x.Name.ToLower() == "creditor" && x.BaseInfoType.Name.ToLower() == "storehousereceiptpayingtype").FirstOrDefault();
        Guid StoreHouseReceiptPayingTypeId = new Guid();
        if (BIStoreHouseReceiptPayingType != null)
        {
            StoreHouseReceiptPayingTypeId = BIStoreHouseReceiptPayingType.ID;
        }

        clsBaseInfo? BIOffOnStoreHouseReceiptType = lstBaseInfoAll.Where(x => x.Name.ToLower() == "%" && x.BaseInfoType.Name.ToLower() == "currencyorpercenttype").FirstOrDefault();
        Guid OffOnStoreHouseReceiptTypeId = new Guid();
        if (BIOffOnStoreHouseReceiptType != null)
        {
            OffOnStoreHouseReceiptTypeId = BIOffOnStoreHouseReceiptType.ID;
        }

        clsStoreHouseReceipt StoreHouseReceipt = new clsStoreHouseReceipt()
        {
            Code = strCode,
            StoreHouseReceiptDate = _now,
            SupplierFactorCode = "",
            ReceiptDate = _now,
            StorehouseReceiptTypeId = StoreHouseReceiptTypeId,
            UserInfoId = null,
            OffOnStoreHouseReceipt = 0,
            OffOnStoreHouseReceiptTypeId = OffOnStoreHouseReceiptTypeId,
            CarryPriceTypeId = null,
            CarryPrice = 0,
            StoreHouseReceiptPayingTypeId = StoreHouseReceiptPayingTypeId,
            IsTemp = true,
            CreatorId = gCurrentUserId,
            InsertDateTime = _now
        };
        context.StoreHouseReceipts.Add(StoreHouseReceipt);
        await context.SaveChangesAsync();

        return new ResultDto<ResultInsertNewStoreHouseReceiptTempDto>()
        {
            IsSuccess = true,
            Message = ConstantKeys.InsertDoneSuccessfully, //"insert was done correctly",
            Data = new ResultInsertNewStoreHouseReceiptTempDto()
            {
                StoreHouseReceiptId = StoreHouseReceipt.ID,
                Code = strCode
            }
        };
    }
}