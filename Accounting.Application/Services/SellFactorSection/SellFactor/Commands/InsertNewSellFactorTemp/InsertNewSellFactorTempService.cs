using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.InsertNewSellFactorTemp;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Commands.InsertNewSellFactorTemp;

public class InsertNewSellFactorTempService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IInsertNewSellFactorTempService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;

    private string GetnerateCode()
    {
        var getLastCode1 = _context.SellFactors.Select(item => new
        {
            Code = item.Code,
            dCode = long.Parse(item.Code),
        }).ToList();

        string Code = "";

        var getLastCode = getLastCode1.OrderByDescending(cc => cc.dCode).FirstOrDefault();
        if (getLastCode == null)
        {

            Code = "000001";
        }
        else
        {
            int intLengthCode = getLastCode.Code.Length;
            if (intLengthCode > 0)
            {
                string strZero = "";
                for (int i = 0; i < intLengthCode; i++)
                {
                    strZero += "0";
                }
                string strNewCode = long.Parse((getLastCode.dCode + 1).ToString()).ToString(strZero);
                Code = strNewCode;
            }
            else
            {
                return "false";

            }
        }
        return Code;
    }

    public async Task<ResultDto<ResultInsertNewSellFactorTempDto>> InsertNewSellFactorTemp()
    {
        string strCode = "";
        while (true)
        {
            strCode = GetnerateCode();
            if (strCode == "false")
            {
                return new ResultDto<ResultInsertNewSellFactorTempDto>()
                {
                    IsSuccess = false,
                    Message = "The code format is messed up, can not added StorehouseReceipt",//فرمت کد بهم ریخته است
                    Data = new ResultInsertNewSellFactorTempDto()
                };
            }
            else
            {
                bool RepeatCode = await _context.SellFactors.AnyAsync(x => x.Code == strCode);
                if (!RepeatCode)
                    break;
            }
        }

        //پیش فرض های درج فاکتور
        Guid SellFactorTypeId = new Guid();
        clsBaseInfo? BISFType = await _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.Name.ToLower() == "normal" && x.BaseInfoType.Name.ToLower() == "sellfactortype").FirstOrDefaultAsync();
        if (BISFType != null)
            SellFactorTypeId = BISFType.ID;

        Guid SellFactorPayingTypeId = new Guid();
        clsBaseInfo? BISFPType = await _context.BaseInfos.FirstOrDefaultAsync(x => x.Name.ToLower() == "debtor" && x.BaseInfoType.Name.ToLower() == "sellfactorpayingtype");
        if (BISFPType != null)
            SellFactorPayingTypeId = BISFPType.ID;

        Guid OffOnSellFactorTypeId = new Guid();
        clsBaseInfo? BICPType = await _context.BaseInfos.FirstOrDefaultAsync(x => x.Name.ToLower() == "%" && x.BaseInfoType.Name.ToLower() == "currencyorpercenttype");
        if (BICPType != null)
            OffOnSellFactorTypeId = BICPType.ID;

        Guid SourceRequestId = new Guid();
        clsBaseInfo? BISource = await _context.BaseInfos.FirstOrDefaultAsync(x => x.Name.ToLower() == "innerwebSite" && x.BaseInfoType.Name.ToLower() == "sourcerequest");
        if (BISource != null)
            SourceRequestId = BISource.ID;

        clsSellFactor sellFactor = new clsSellFactor()
        {
            BuyerId = null,
            Code = strCode,
            RecieptDate = _now,
            OffOnSellFactor = 0,
            OffOnSellFactorTypeId = OffOnSellFactorTypeId,
            SellFactorPayingTypeId = SellFactorPayingTypeId,
            DocumentNumber = null,
            SellFactorTypeId = SellFactorTypeId,
            SourceRequestId = SourceRequestId,
            review = 1,
            IsTemp = true
        };
        _context.SellFactors.Add(sellFactor);
        await _context.SaveChangesAsync();

        return new ResultDto<ResultInsertNewSellFactorTempDto>()
        {
            IsSuccess = true,
            Message = ConstantKeys.InsertDoneSuccessfully, //"insert was done correctly",
            Data = new ResultInsertNewSellFactorTempDto()
            {
                SellFactorId = sellFactor.ID,
                Code = strCode,
            }
        };
    }
}