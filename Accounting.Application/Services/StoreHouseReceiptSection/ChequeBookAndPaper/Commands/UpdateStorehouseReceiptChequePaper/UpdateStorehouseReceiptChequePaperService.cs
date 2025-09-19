using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.UpdateStorehouseReceiptChequePaper;
using Accounting.Application.Services.Common.ChangeCurrency;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsCurrencyEnum;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.UpdateStorehouseReceiptChequePaper;


public class UpdateStorehouseReceiptChequePaperService(IDataBaseContext context) : IUpdateStorehouseReceiptChequePaperService
{
    private readonly IDataBaseContext _context = context;

    public ResultDto UpdateStorehouseReceiptChequePaper(UpdateStorehouseReceiptChequePaperFrm Request)
    {
        clsStorehouseReceiptChequePaper? StorehouseReceiptChequePaper = _context.StorehouseReceiptChequePapers.FirstOrDefault(x => x.ID == Request.StorehouseReceiptChequePaperId);

        if (StorehouseReceiptChequePaper == null)
        {
            return new ResultDto
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound,
            };
        }

        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
        List<clsBaseInfo> lstBaseInfoAll = _context.BaseInfos.Include(x => x.BaseInfoType).Include(x => x.BaseInfoTranslates).ToList();

        clsBaseInfo BaseInfo1 = lstBaseInfoAll.First(x => x.ID == CurrentCurrencyId);
        string CurrentCurrencyName = BaseInfo1.Name;
        string FromCurrency = BaseInfo1.Name;
        string ToCurrency = lstBaseInfoAll.First(x => x.ID == Request.OtherCurrencyId).Name;

        //در صورنی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
        bool blnIsDoneCurrencyRound = false;
        bool blnIsDoneCurrencyChanged = false;

        if (FromCurrency.ToLower() != ToCurrency.ToLower())
        {
            blnIsDoneCurrencyChanged = true;
        }

        if (CurrentCurrencyName.ToLower() == "rial")
        {
            blnIsDoneCurrencyRound = true;
        }

        clsStoreHouseReceipt? storeHouseReceipt = _context.StoreHouseReceipts
                            .Include(x => x.StoreHouseReceiptOtherCurrencies).ThenInclude(x => x.CurrencyType)
                            .FirstOrDefault(x => x.ID == StorehouseReceiptChequePaper.StorehouseReceiptId);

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
                    if (Request.OtherCurrencyId != storeHouseReceiptOtherCurrency.CurrencyTypeId)
                    {
                        return new ResultDto()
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
        decimal ValueInBaseCurrency = 0;
        if (currencyConversionRate != null)
            ValueInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, Request.Value);

        StorehouseReceiptChequePaper.ChequePaperId = Request.ChequePaperId;
        StorehouseReceiptChequePaper.IsChequeOfDay = Request.IsChequeOfDay;
        StorehouseReceiptChequePaper.DueDate = Request.DueDate;
        StorehouseReceiptChequePaper.IssuanceDate = Request.IssuanceDate;
        StorehouseReceiptChequePaper.Value = Request.Value;
        StorehouseReceiptChequePaper.ValueInBaseCurrency = ValueInBaseCurrency;

        if (Request.IsChequeOfDay)
        {
            StorehouseReceiptChequePaper.IssuanceDate = Request.DueDate;
        }

        _context.SaveChanges();

        string strMessage = ConstantKeys.UpdateDoneSuccessfully; //"Update was successful";
        return new ResultDto
        {
            IsSuccess = true,
            Message = strMessage,
        };
    }
}