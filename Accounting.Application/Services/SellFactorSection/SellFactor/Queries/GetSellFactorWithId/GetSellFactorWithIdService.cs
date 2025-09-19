using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorWithId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorWithId;

public class GetSellFactorWithIdService : IGetSellFactorWithIdService
{
    private readonly IDataBaseContext _context;
    public GetSellFactorWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    private List<AccountingHeadForGetSellFactorWithIdDto> GetlstAccountingHeadForSellFactor(Guid SellFactorId)
    {
        List<clsAccountingHeadSellFactor> AccountingHeadForSellFactor =
            _context.AccountingHeadSellFactors.Where(x => x.SellFactorId == SellFactorId).ToList();
        List<clsAccountingHeadDefaultForReciepts> AccountingHeadDefaultForReciept =
            _context.AccountingHeadDefaultForRecieptses.Include(x => x.AccountingHead).Include(x => x.QuestionSetting).Where(x => x.IsActive == true && x.QuestionSetting.Question.Contains("SellFactor")).ToList();

        List<AccountingHeadForGetSellFactorWithIdDto> lst = new List<AccountingHeadForGetSellFactorWithIdDto>();
        foreach (var item in AccountingHeadDefaultForReciept)
        {
            //bool blnCheck = true;
            AccountingHeadForGetSellFactorWithIdDto Ah = new AccountingHeadForGetSellFactorWithIdDto
            {
                AccountingHeadId = item.AccountingHeadId,
                QuestionSettingId = item.QuestionSettingId,
                Abbreviation = item.QuestionSetting.Abbreviation,
                IsPerson = item.AccountingHead.IsPerson,
            };
            foreach (var item1 in AccountingHeadForSellFactor)
            {
                if (item.QuestionSettingId == item1.QuestionSettingId)
                {
                    Ah.AccountingHeadId = item1.AccountingHeadId;
                    Ah.UserId = item1.UserId;
                    //blnCheck = false;
                    break;
                }
            }
            //if (blnCheck)
            //{
            //    Ah.AccountingHeadId = item.AccountingHeadId;
            //}
            lst.Add(Ah);
        }
        return lst;
    }

    private List<AHSFPTMForGetSellFactorWithIdDto> GetlstAccountingHeadForSellFactorPayingTypeMixeds(Guid SellFactorPayingTypeMixedId)
    {
        List<clsAccountingHeadSellFactorPayingTypeMixed> AccountingHeadForSellFactorPayingTypeMixed =
            _context.AccountingHeadSellFactorPayingTypeMixeds.Where(x => x.SellFactorPayingTypeMixedId == SellFactorPayingTypeMixedId).ToList();
        List<clsAccountingHeadDefaultForReciepts> AccountingHeadDefaultForReciept =
            _context.AccountingHeadDefaultForRecieptses.Include(x => x.QuestionSetting).Where(x => x.IsActive == true && x.QuestionSetting.Question.Contains("SellFactor")).ToList();
        List<AHSFPTMForGetSellFactorWithIdDto> lst = new List<AHSFPTMForGetSellFactorWithIdDto>();
        foreach (var item in AccountingHeadDefaultForReciept)
        {
            //bool blnCheck = true;
            AHSFPTMForGetSellFactorWithIdDto Ah = new AHSFPTMForGetSellFactorWithIdDto
            {
                AccountingHeadId = item.AccountingHeadId,
                QuestionSettingId = item.QuestionSettingId,
                Abbreviation = item.QuestionSetting.Abbreviation,
            };
            foreach (var item1 in AccountingHeadForSellFactorPayingTypeMixed)
            {
                if (item.QuestionSettingId == item1.QuestionSettingId)
                {
                    Ah.UserId = item1.UserId;
                    Ah.AccountingHeadId = item1.AccountingHeadId;
                    //blnCheck = false;
                    break;
                }
            }
            //if (blnCheck)
            //{
            //    Ah.AccountingHeadId = item.AccountingHeadId;
            //}
            lst.Add(Ah);
        }
        return lst;
    }

    public ResultDto<ResultGetSellFactorWithIdDto> GetSellFactorWithId(RequestGetSellFactorWithIdDto Request)
    {
        //var QuestionSetting = _context.QuestionSettings
        //    .Where(x => x.Abbreviation.ToUpper() == "CCCS")
        //    .Select(QS => QS.Settings.FirstOrDefault().AnswerInBaseInfoId).FirstOrDefault();

        var QuestionSetting = _context.QuestionSettings
                        .Where(x => x.Abbreviation.ToUpper() == "CCCS")
                        .Select(QS => new
                        {
                            CurrencyTypeId = QS.Settings.FirstOrDefault().AnswerInBaseInfoId,
                            CurrencyTypeName = QS.Settings.FirstOrDefault().Answer.BaseInfoTranslates.FirstOrDefault() != null ?
                            QS.Settings.FirstOrDefault().Answer.BaseInfoTranslates.FirstOrDefault().Name :
                            QS.Settings.FirstOrDefault().Answer.Name,
                        }).AsQueryable().FirstOrDefault();

        var qrySellFactor = _context.SellFactors
            //.Include(x => x.SellFactorPayingType).Include(x => x.SellFactorChequePapers)
            //.Include(x => x.SellFactorPayingTypeMixeds).ThenInclude(x => x.PayingType)
            //.Include(x => x.SellFactorPayingTypeMixeds).ThenInclude(x => x.SellFactorPayingTypeMixedChequePapers)
            //.Include(x => x.SellFactorOtherCurrencies)
            //.Include(x => x.OffOnSellFactorType)
            .Where(x => x.ID == Request.SellFactorId)
            //.AsEnumerable()
            .Select(item => new ResultGetSellFactorWithIdDto
            {
                Code = item.Code,
                ReceiptDate = item.RecieptDate,
                BuyerId = item.BuyerId,
                OffOnSellFactor = item.OffOnSellFactor,
                OffOnSellFactorInBaseCurrency = item.OffOnSellFactorInBaseCurrency,
                OffOnSellFactorTypeId = item.OffOnSellFactorTypeId,
                OffOnSellFactorTypeLabel = item.OffOnSellFactorType.Name,
                SellFactorPayingTypeId = item.SellFactorPayingTypeId,
                SellFactorTypeId = item.SellFactorTypeId,
                SellFactorTypeName = item.SellFactorType.Name,
                CarryPriceTypeId = item.CarryPriceTypeId,
                CarryPrice = item.CarryPrice,
                CarryPriceInBaseCurrency = item.CarryPriceInBaseCurrency,
                IsCarryPriceByOur = item.IsCarryPriceByOur,
                DocumentNumber = item.DocumentNumber,
                NumOfDoc = item.NumOfDoc,
                Description = item.Description,
                Confirm = item.Confirm,
                OtherCurrencyTypeName = item.SellFactorOtherCurrencies.FirstOrDefault() == null ? QuestionSetting.CurrencyTypeName :
                    item.SellFactorOtherCurrencies.FirstOrDefault().CurrencyType.BaseInfoTranslates.FirstOrDefault() != null ?
                    item.SellFactorOtherCurrencies.FirstOrDefault().CurrencyType.BaseInfoTranslates.First().Name :
                    item.SellFactorOtherCurrencies.FirstOrDefault().CurrencyType.Name,
                OtherCurrencyTypeId = item.SellFactorOtherCurrencies.FirstOrDefault() == null ? QuestionSetting.CurrencyTypeId :
                    item.SellFactorOtherCurrencies.First().CurrencyTypeId,
                VisitorToSellFactorId = item.VisitorId,//item.SellFactorVisitor != null ? item.SellFactorVisitor.VisitorId : null,
                LstPayingTypeMixedForSellFactorInsert = item.SellFactorPayingTypeMixeds == null ? null : item.SellFactorPayingTypeMixeds
                .Select(x => new PayingTypeMixedForGetSellFactorWithIdDto
                {
                    ValuePrice = x.ValuePrice,
                    PayingTypeId = x.PayingTypeId,
                    PayingTypeName = x.PayingType.Name,
                    NumOfDoc = x.NumOfDoc,
                    SellFactorPayingTypeMixedId = x.ID,
                    //lstAHSFPM = GetlstAccountingHeadForSellFactorPayingTypeMixeds(x.ID),
                    //x.AccountingHeadSellFactorPayingTypeMixeds == null ? null : x.AccountingHeadSellFactorPayingTypeMixeds.Select(xx => new AHSFPTMForGetSellFactorWithIdDto
                    //{
                    //    AccountingHeadId = xx.AccountingHeadId,
                    //    QuestionSettingId = xx.QuestionSettingId
                    //}).ToList(),
                    lstPayingTypeMixChequePaper = x.SellFactorPayingTypeMixedChequePapers == null ? null : 
                    x.SellFactorPayingTypeMixedChequePapers.Select(xx => new PTMChequePaperForGetSellFactorWithIdDto
                    {
                        AccountNum = xx.AccountNum,
                        BackNumber = xx.BackNumber,
                        BankId = xx.BankId,
                        BranchName = xx.BranchName,
                        Description = xx.Description,
                        DueDate = xx.DueDate,
                        IssuanceDate = xx.IssuanceDate,
                        OwnerCheque = xx.OwnerCheque,
                        SerialNumber = xx.SerialNumber,
                        UserId = xx.UserId,
                        Value = xx.Value,
                        ValueInBaseCurrency = xx.ValueInBaseCurrency,
                    }).ToList(),
                }).ToList(),
                //lstAccountingHeadForSellFactor = GetlstAccountingHeadForSellFactor(item.ID),
                //item.AccountingHeadSellFactors.Select(x => new AccountingHeadForGetSellFactorWithIdDto
                //{
                //    AccountingHeadId = x.AccountingHeadId,
                //    QuestionSettingId = x.QuestionSettingId,
                //}).ToList(),
                lstSellFactorChequePaper = item.SellFactorChequePapers == null ? null : item.SellFactorChequePapers.Select(x => new ChequePaperForGetSellFactorWithIdDto
                {
                    AccountNum = x.AccountNum,
                    BackNumber = x.BackNumber,
                    BankId = x.BankId,
                    BranchName = x.BranchName,
                    Description = x.Description,
                    DueDate = x.DueDate,
                    IssuanceDate = x.IssuanceDate,
                    OwnerCheque = x.OwnerCheque,
                    SerialNumber = x.SerialNumber,
                    UserId = x.UserId,
                    Value = x.Value,
                    ValueInBaseCurrency = x.ValueInBaseCurrency,
                }).ToList(),
                UserRequesterId = item.SellFactorRequesterReceiver != null ? item.SellFactorRequesterReceiver.UserRequesterId : null,
                UserReceiverId = item.SellFactorRequesterReceiver != null ? item.SellFactorRequesterReceiver.UserReceiverId : null,
            }).AsQueryable();

        if (qrySellFactor.Count() != 0)
        {
            string strMessage = ConstantKeys.RecordFound; //"The record found";
            ResultGetSellFactorWithIdDto? ResultGetSellFactor = qrySellFactor.FirstOrDefault();
            //bool FixConfirm = ResultGetSellFactor.Confirm == null ? false : ResultGetSellFactor.Confirm.Value;
            //if (FixConfirm)
            //{
            //    return new ResultDto<ResultGetSellFactorWithIdDto>()
            //    {
            //        Data = null,
            //        IsSuccess = false,
            //        Message = ConstantKeys.RecordConfirmed //"this record has confirmed,can not edit it",
            //    };
            //}
            ResultGetSellFactor.lstAccountingHeadForSellFactor = GetlstAccountingHeadForSellFactor(Request.SellFactorId);
            foreach (var item in ResultGetSellFactor.LstPayingTypeMixedForSellFactorInsert)
            {
                item.lstAHSFPM = GetlstAccountingHeadForSellFactorPayingTypeMixeds(item.SellFactorPayingTypeMixedId);
            }
            return new ResultDto<ResultGetSellFactorWithIdDto>()
            {
                Data = ResultGetSellFactor,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound; //"The record was not found";
            return new ResultDto<ResultGetSellFactorWithIdDto>()
            {
                Data = new ResultGetSellFactorWithIdDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}
