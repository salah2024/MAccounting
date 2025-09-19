using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.InsertStorehouseReceiptChequePaper;
using Accounting.Application.Services.Common.ChangeCurrency;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Forms;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.InsertNewProductModelStoreHouseReceipt;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.BankAndCheque;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsCurrencyEnum;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.InsertStorehouseReceiptChequePaper;

public class InsertStorehouseReceiptChequePaperService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IInsertStorehouseReceiptChequePaperService
{
    private IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();

    public ResultDto<ResultInsertStorehouseReceiptChequePaperDto> InsertStorehouseReceiptChequePaper(InsertStorehouseReceiptChequePaperFrm request)
    {
        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
        List<clsBaseInfo> lstBaseInfoAll = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
        clsBaseInfo BaseInfo1 = lstBaseInfoAll.First(x => x.ID == CurrentCurrencyId);
        string FromCurrency = BaseInfo1.Name;
        string ToCurrency = lstBaseInfoAll.First(x => x.ID == request.OtherCurrencyId).Name;

        //در صورتی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
        bool blnIsDoneCurrencyRound = false;
        bool blnIsDoneCurrencyChanged = false;

        if (FromCurrency.ToLower() != ToCurrency.ToLower())
        {
            blnIsDoneCurrencyChanged = true;
        }

        //if (FromCurrency.ToLower() == "rial")
        //{
        //    blnIsDoneCurrencyRound = true;
        //}


        clsStoreHouseReceipt? storeHouseReceipt = _context.StoreHouseReceipts.Include(x => x.OffOnStoreHouseReceiptType)
                                  .Include(x => x.StoreHouseReceiptOtherCurrencies).ThenInclude(x => x.CurrencyType)
                                  .FirstOrDefault(x => x.ID == request.StorehouseReceiptId);


        clsStoreHouseReceiptOtherCurrency? storeHouseReceiptOtherCurrency = null;
        CurrencyEnum enumFromCurrency = CurrencyEnum.Rial;
        CurrencyEnum enumToCurrency = CurrencyEnum.Rial;

        if (storeHouseReceipt != null)
        {
            if (storeHouseReceipt.StoreHouseReceiptOtherCurrencies.Count != 0)
            {
                storeHouseReceiptOtherCurrency = storeHouseReceipt.StoreHouseReceiptOtherCurrencies.FirstOrDefault();
                if (storeHouseReceiptOtherCurrency != null)
                {
                    if (request.OtherCurrencyId != storeHouseReceiptOtherCurrency.CurrencyTypeId)
                    {
                        return new ResultDto<ResultInsertStorehouseReceiptChequePaperDto>()
                        {
                            IsSuccess = false,
                            Message = "Currency Sended Not Set With StoreHouseReceipt Currency",
                        };
                    }
                }
            }
        }

        if (ToCurrency.ToLower() != "rial")
        {
            blnIsDoneCurrencyRound = false;
        }
        else if (ToCurrency.ToLower() == "rial")
        {
            blnIsDoneCurrencyRound = true;
        }

        switch (FromCurrency.ToLower())
        {
            case "rial":
                enumFromCurrency = CurrencyEnum.Rial;
                break;
            case "dolar":
                enumFromCurrency = CurrencyEnum.Dolar;
                break;
            case "$":
                enumFromCurrency = CurrencyEnum.Dolar;
                break;
            case "dinar":
                enumFromCurrency = CurrencyEnum.Dinar;
                break;
            case "euro":
                enumFromCurrency = CurrencyEnum.Euro;
                break;
            case "pond":
                enumFromCurrency = CurrencyEnum.Pond;
                break;
            default:
                break;
        }


        switch (ToCurrency.ToLower())
        {
            case "rial":
                enumToCurrency = CurrencyEnum.Rial;
                break;
            case "dolar":
                enumToCurrency = CurrencyEnum.Dolar;
                break;
            case "$":
                enumToCurrency = CurrencyEnum.Dolar;
                break;
            case "dinar":
                enumToCurrency = CurrencyEnum.Dinar;
                break;
            case "euro":
                enumToCurrency = CurrencyEnum.Euro;
                break;
            case "pond":
                enumToCurrency = CurrencyEnum.Pond;
                break;
            default:
                break;
        }

        clsCurrencyConversionRate? currencyConversionRate = null;
        if (blnIsDoneCurrencyChanged)
        {
            currencyConversionRate = _context.CurrencyConversionRates.FirstOrDefault(x => x.IsActive == true && x.FromCurrency == enumFromCurrency && x.ToCurrency == enumToCurrency);
        }

        decimal SHRChequePaperValue = 0;
        if (currencyConversionRate != null)
            SHRChequePaperValue = clsChangeToCurrencyBase.Change(currencyConversionRate, request.Value);

        clsStorehouseReceiptChequePaper storehouseReceiptChequePaper = new clsStorehouseReceiptChequePaper
        {
            ChequePaperId = request.ChequePaperId,
            StorehouseReceiptId = request.StorehouseReceiptId,
            IsChequeOfDay = request.IsChequeOfDay,
            IssuanceDate = request.IssuanceDate,
            DueDate = request.DueDate,
            Value = request.Value,
            ValueInBaseCurrency = SHRChequePaperValue,
            review = 1,
            //StoreHouseReceiptReviewNumber = storeHouseReceipt.review,
            CreatorId = _userId,
            InsertDateTime = _now
        };
        if (request.IsChequeOfDay)
        {
            storehouseReceiptChequePaper.DueDate = request.IssuanceDate;
        }
        _context.StorehouseReceiptChequePapers.Add(storehouseReceiptChequePaper);


        clsChequePaper? chequePaper = _context.ChequePapers.FirstOrDefault(x => x.ID == request.ChequePaperId);
        if (chequePaper != null)
        {
            clsBaseInfo? baseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).FirstOrDefault(x => x.Name.ToLower() == "issued" && x.BaseInfoType.Name.ToLower() == "chequepaperstatus");
            //چک به حالت صادر شده تغییر وضعیت میابد
            if (baseInfo != null)
                chequePaper.StatusId = baseInfo.ID;
        }
        _context.SaveChanges();

        return new ResultDto<ResultInsertStorehouseReceiptChequePaperDto>()
        {
            IsSuccess = true,
            Message = ConstantKeys.InsertDoneSuccessfully, //"insert was done correctly",
            Data = new ResultInsertStorehouseReceiptChequePaperDto()
            {
                StorehouseReceiptChequePaperId = storehouseReceiptChequePaper.ID
            }
        };
    }
}