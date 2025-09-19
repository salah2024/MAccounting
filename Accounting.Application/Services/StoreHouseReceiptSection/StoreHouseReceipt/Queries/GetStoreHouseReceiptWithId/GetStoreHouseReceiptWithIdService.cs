using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithId;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithId;

//public class ResultStoreHouseReceiptWithIdDto
//{
//    public Guid ID { get; set; }
//    public string Code { get; set; }
//    public Guid StoreHouseReceiptPayingTypeId { get; set; }
//    public clsBaseInfo StoreHouseReceiptPayingType { get; set; }
//    public Guid? UserInfoId { get; set; }
//    public clsUserInfo? UserInfo { get; set; }
//    public bool IsCarryPriceByOur { get; set; }
//    public clsBaseInfo carryPriceType { get; set; }
//    public decimal CarryPrice { get; set; }
//    public decimal OffOnStoreHouseReceipt { get; set; }
//    public Guid OffOnStoreHouseReceiptTypeId { get; set; }
//    public clsBaseInfo OffOnStoreHouseReceiptType { get; set; }
//    public string OffOnStoreHouseReceiptTypeName { get; set; }
//    public clsBaseInfo StoreHouseReceiptType { get; set; }
//    public string StoreHouseReceiptTypeName { get; set; }
//    public long? DocumentNumber { get; set; }
//    public string? NumOfDoc { get; set; }
//    public ICollection<clsProductModelStoreHouseReceipt> ProductModelStoreHouseReceipts { get; set; }
//    public ICollection<clsAccountingHeadStoreHouseReceipt> AccountingHeadStoreHouseReceipts { get; set; }
//    public ICollection<clsStoreHouseReceiptPayingTypeMixed> StoreHouseReceiptPayingTypeMixeds { get; set; }
//    public ICollection<clsStoreHouseReceiptDocsMedia> StoreHouseReceiptDocsMedias { get; set; }
//    public ICollection<clsStoreHouseReceiptOtherCurrency> StoreHouseReceiptOtherCurrencies { get; set; }
//    public ICollection<clsStorehouseReceiptChequePaper> StorehouseReceiptChequePapers { get; set; }
//}

public class GetStoreHouseReceiptWithIdService(IDataBaseContext context) : IGetStoreHouseReceiptWithIdService
{
    private readonly IDataBaseContext _context = context;

    private List<AccountingHeadForStoreHouseReceiptDto> GetlstAccountingHeadForStoreHouseReceipt(Guid StoreHouseReceiptId)
    {
        List<clsAccountingHeadStoreHouseReceipt> AccountingHeadForStoreHouseReceipt = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StoreHouseReceiptId).ToList();
        List<clsAccountingHeadDefaultForReciepts> AccountingHeadDefaultForReciept =
            _context.AccountingHeadDefaultForRecieptses.Include(x => x.AccountingHead).Include(x => x.QuestionSetting).Where(x => x.IsActive == true && x.QuestionSetting.Question.Contains("StorehouseReciept")).ToList();
        List<AccountingHeadForStoreHouseReceiptDto> lst = new List<AccountingHeadForStoreHouseReceiptDto>();
        foreach (var item in AccountingHeadDefaultForReciept)
        {
            bool blnCheck = true;
            AccountingHeadForStoreHouseReceiptDto Ah = new AccountingHeadForStoreHouseReceiptDto
            {
                AccountingHeadId = item.AccountingHeadId,
                QuestionSettingId = item.QuestionSettingId,
                Abbreviation = item.QuestionSetting.Abbreviation,
                IsPerson = item.AccountingHead.IsPerson,
            };
            foreach (var item1 in AccountingHeadForStoreHouseReceipt)
            {
                if (item.QuestionSettingId == item1.QuestionSettingId)
                {
                    Ah.AccountingHeadId = item1.AccountingHeadId;
                    Ah.UserId = item1.UserId;
                    blnCheck = false;
                    break;
                }
            }
            if (blnCheck)
            {
                Ah.AccountingHeadId = item.AccountingHeadId;
            }
            lst.Add(Ah);
        }
        return lst;
    }

    private List<AccountingHeadStoreHouseReceiptPayingTypeMixedForGetSHRWithIdDto> GetlstAccountingHeadForStorehousePayingTypeMixeds(Guid StoreHouseReceiptPayingTypeMixedId)
    {
        List<clsAccountingHeadStoreHouseReceiptPayingTypeMixed> AccountingHeadForStoreHouseReceiptPayingTypeMixed = _context.AccountingHeadStoreHouseReceiptPayingTypeMixeds
                .Where(x => x.StoreHouseReceiptPayingTypeMixedId == StoreHouseReceiptPayingTypeMixedId).ToList();
        List<clsAccountingHeadDefaultForReciepts> AccountingHeadDefaultForReciept =
            _context.AccountingHeadDefaultForRecieptses.Include(x => x.QuestionSetting).Where(x => x.IsActive == true && x.QuestionSetting.Question.Contains("StorehouseReciept")).ToList();
        List<AccountingHeadStoreHouseReceiptPayingTypeMixedForGetSHRWithIdDto> lst = new List<AccountingHeadStoreHouseReceiptPayingTypeMixedForGetSHRWithIdDto>();
        foreach (var item in AccountingHeadDefaultForReciept)
        {
            bool blnCheck = true;
            AccountingHeadStoreHouseReceiptPayingTypeMixedForGetSHRWithIdDto Ah = new AccountingHeadStoreHouseReceiptPayingTypeMixedForGetSHRWithIdDto
            {
                QuestionSettingId = item.QuestionSettingId,
                Abbreviation = item.QuestionSetting.Abbreviation
            };
            foreach (var item1 in AccountingHeadForStoreHouseReceiptPayingTypeMixed)
            {
                if (item.QuestionSettingId == item1.QuestionSettingId)
                {
                    Ah.AccountingHeadId = item1.AccountingHeadId;
                    blnCheck = false;
                    break;
                }
            }
            if (blnCheck)
            {
                Ah.AccountingHeadId = item.AccountingHeadId;
            }
            lst.Add(Ah);
        }
        return lst;
    }

    public ResultDto<ResultStoreHouseReceiptWithIdDto> GetStoreHouseReceiptWithId(RequestStoreHouseReceiptWithIdDto Request)
    {
        //var QuestionSetting = _context.QuestionSettings
        //            .Where(x => x.Abbreviation.ToUpper() == "CCCS")
        //            .Select(QS => QS.Settings.FirstOrDefault().AnswerInBaseInfoId).FirstOrDefault();

        var QuestionSetting = _context.QuestionSettings
                .Where(x => x.Abbreviation.ToUpper() == "CCCS")
                .Select(QS => new
                {
                    CurrencyTypeId = QS.Settings.FirstOrDefault().AnswerInBaseInfoId,
                    CurrencyTypeName = QS.Settings.FirstOrDefault().Answer.BaseInfoTranslates.FirstOrDefault() != null ?
                            QS.Settings.FirstOrDefault().Answer.BaseInfoTranslates.FirstOrDefault().Name :
                            QS.Settings.FirstOrDefault().Answer.Name,
                }).AsQueryable().FirstOrDefault();

        //var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
        var qryStoreHouseReceipt = _context.StoreHouseReceipts
                    //.Include(x => x.StoreHouseReceiptPayingType)
                    //.Include(x => x.StorehouseReceiptChequePapers)
                    //.Include(x => x.StoreHouseReceiptPayingTypeMixeds).ThenInclude(x => x.PayingType)
                    //.Include(x => x.StoreHouseReceiptPayingTypeMixeds).ThenInclude(x => x.StoreHouseReceiptPayingTypeMixedChequePapers)
                    //.Include(x => x.StoreHouseReceiptOtherCurrencies)
                    //.Include(x => x.OffOnStoreHouseReceiptType)
                    //.Include(x => x.UserInfo).DefaultIfEmpty()
                    //.Include(x => x.ProductModelStoreHouseReceipts).ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product)
                    //.Include(x => x.StorehouseReceiptChequePapers).ThenInclude(x => x.ChequePaper)
                    .Where(x => x.ID == Request.StoreHouseReceiptId)
            //.AsEnumerable()
            .Select(p => new ResultStoreHouseReceiptWithIdDto()
            {
                Code = p.Code,
                StoreHouseReceiptDate = p.StoreHouseReceiptDate,
                SupplierFactorCode = p.SupplierFactorCode,
                ReceiptDate = p.ReceiptDate,
                StoreHouseReceiptTypeId = p.StorehouseReceiptTypeId,
                UserInfoId = p.UserInfoId,
                DocumentNumber = p.DocumentNumber,
                NumOfDoc = p.NumOfDoc,
                OffOnStoreHouseReceipt = p.OffOnStoreHouseReceipt,
                OffOnStoreHouseReceiptInBaseCurrency = p.OffOnStoreHouseReceiptInBaseCurrency,
                OffOnStoreHouseReceiptTypeId = p.OffOnStoreHouseReceiptTypeId,
                OffOnStoreHouseReceiptTypeLabel = p.OffOnStoreHouseReceiptType.Name,
                CarryPriceTypeId = p.CarryPriceTypeId,
                CarryPrice = p.CarryPrice,
                CarryPriceInBaseCurrency = p.CarryPriceInBaseCurrency,
                AllPrice = p.AllPrice,
                AllPriceInBaseCurrency = p.AllPriceInBaseCurrency,
                AllPriceWithFactorOff = p.AllPriceWithFactorOff,
                AllPriceWithFactorOffInBaseCurrency = p.AllPriceWithFactorOffInBaseCurrency,
                CountOfProductModel = p.CountOfProductModel,
                StoreHouseReceiptPayingTypeId = p.StoreHouseReceiptPayingTypeId,
                OtherCurrencyTypeName = p.StoreHouseReceiptOtherCurrencies.FirstOrDefault() == null ? QuestionSetting.CurrencyTypeName :
                      p.StoreHouseReceiptOtherCurrencies.First().CurrencyType.BaseInfoTranslates.FirstOrDefault() != null ?
                      p.StoreHouseReceiptOtherCurrencies.First().CurrencyType.BaseInfoTranslates.First().Name :
                      p.StoreHouseReceiptOtherCurrencies.First().CurrencyType.Name,
                OtherCurrencyTypeId = p.StoreHouseReceiptOtherCurrencies.FirstOrDefault() == null ? QuestionSetting.CurrencyTypeId :
                    p.StoreHouseReceiptOtherCurrencies.First().CurrencyTypeId,
                Description = p.Description,
                IsCarryPriceByOur = p.IsCarryPriceByOur,
                PayingTypeName = p.StoreHouseReceiptPayingType.Name,
                Confirm = p.Confirm,
                //lstSHRDocs =p.StoreHouseReceiptDocses.Select(SHRD=>new StorehouseReceiptDocsForGetSHRWithIdDto
                //{
                //    Description=SHRD.Description,
                //    DocDate=SHRD.DocDate,
                //    DocName=SHRD.DocName,
                //    DocNum=SHRD.DocNum,
                //    DocTypeId=SHRD.DocTypeId,
                //}).ToList(),
                lstPayingTypeMix = p.StoreHouseReceiptPayingTypeMixeds.Select(PT => new PayingTypeMixedDto
                {
                    StoreHouseReceiptPayingTypeMixedId = PT.ID,
                    PayingTypeId = PT.PayingTypeId,
                    //lstSHRDocs = PT.StoreHouseReceiptPayingTypeMixedDocses.Select(SHRPTMD => new PayingTypeMixedStorehouseReceiptDocsForGetSHRWithIdDto
                    //{
                    //    Description = SHRPTMD.Description,
                    //    DocDate = SHRPTMD.DocDate,
                    //    DocName = SHRPTMD.DocName,
                    //    DocNum = SHRPTMD.DocNum,
                    //    DocTypeId = SHRPTMD.DocTypeId
                    //}).ToList(),
                    NumOfDoc = PT.NumOfDoc,
                    ValuePrice = PT.ValuePrice,
                    ValuePriceInBaseCurrency = PT.ValuePriceInBaseCurrency,
                    PayingTypeName = PT.PayingType.Name,
                    //lstAHSHRPM = GetlstAccountingHeadForStorehousePayingTypeMixeds(PT.ID),
                    //PT.AccountingHeadStoreHouseReceiptPayingTypeMixeds != null ? PT.AccountingHeadStoreHouseReceiptPayingTypeMixeds.Select(AHSHRPTM => new AccountingHeadStoreHouseReceiptPayingTypeMixedForGetSHRWithIdDto
                    //{
                    //    AccountingHeadId = AHSHRPTM.AccountingHeadId,
                    //    QuestionSettingId = AHSHRPTM.QuestionSettingId
                    //}).ToList() : null,
                    lstPayingTypeMixChequePaper = PT.StoreHouseReceiptPayingTypeMixedChequePapers != null ? PT.StoreHouseReceiptPayingTypeMixedChequePapers
                    .Select(SHRPTMCP => new InsertPayingTypeMixedChequePaperForGetSHRWithIdDto
                    {
                        ChequePaperId = SHRPTMCP.ChequePaperId,
                        DueDate = SHRPTMCP.DueDate,
                        IsChequeOfDay = SHRPTMCP.IsChequeOfDay,
                        IssuanceDate = SHRPTMCP.IssuanceDate,
                        Value = SHRPTMCP.Value,
                        ValueInBaseCurrency = SHRPTMCP.ValueInBaseCurrency
                    }).ToList() : null
                }).ToList(),
                //lstAccountingHeadForStoreHouseReceipt = GetlstAccountingHeadForStoreHouseReceipt(p.ID),
                lstStorehouseReceiptChequePaper = p.StorehouseReceiptChequePapers != null ? p.StorehouseReceiptChequePapers
                .Select(item => new ChequePaperForGetStorehouseReceiptWithIdDto
                {
                    ChequePaperId = item.ChequePaperId,
                    DueDate = item.DueDate,
                    IsChequeOfDay = item.IsChequeOfDay,
                    IssuanceDate = item.IssuanceDate,
                    Value = item.Value,
                    ValueInCurrencyBase = item.ValueInBaseCurrency
                }).ToList() : null
            }).AsQueryable();

        if (qryStoreHouseReceipt.Count() != 0)
        {
            string strMessage = ConstantKeys.RecordFound; //"The record found";
            ResultStoreHouseReceiptWithIdDto? ResultStoreHouseReceipt = qryStoreHouseReceipt.FirstOrDefault();
            //bool FixConfirm = ResultStoreHouseReceipt.Confirm == null ? false : ResultStoreHouseReceipt.Confirm.Value;
            //if (FixConfirm)
            //{
            //    return new ResultDto<ResultStoreHouseReceiptWithIdDto>()
            //    {
            //        Data = null,
            //        IsSuccess = false,
            //        Message = ConstantKeys.RecordConfirmed //"this record has confirmed,can not edit it",
            //    };
            //}
            ResultStoreHouseReceipt.lstAccountingHeadForStoreHouseReceipt = GetlstAccountingHeadForStoreHouseReceipt(Request.StoreHouseReceiptId);
            foreach (var item in ResultStoreHouseReceipt.lstPayingTypeMix)
            {
                item.lstAHSHRPM = GetlstAccountingHeadForStorehousePayingTypeMixeds(item.StoreHouseReceiptPayingTypeMixedId);
            }
            return new ResultDto<ResultStoreHouseReceiptWithIdDto>()
            {
                Data = ResultStoreHouseReceipt,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound;//"The record was not found";
            return new ResultDto<ResultStoreHouseReceiptWithIdDto>()
            {
                Data = new ResultStoreHouseReceiptWithIdDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}
