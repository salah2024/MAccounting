using Accounting.Application.Interface.DocumentSection.Reports.Persons.Queries.GetAllPersonsAccount;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelInsertedInSellFactor;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceiptWithoutParameter;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.GetAllPersonsAccount;

public class CurrentCurrencyForGetAllCustomerDto
{
    public Guid ID { get; set; }
    public string CurrencyName { get; set; }
}

public class GetAllPersonsAccountService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllPersonsAccountService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly Guid languageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public ResultDto<ResultGetAllPersonsAccountDto> GetAllPersonsAccount(RequestGetAllPersonsAccountDto Request)
    {
        int rowsCount = 0;
        int rowsCount1 = 0;

        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
        CurrentCurrencyForGetAllCustomerDto BaseInfo =
            _context.BaseInfos.Include(x => x.BaseInfoTranslates).Select(x => new CurrentCurrencyForGetAllCustomerDto
            {
                ID = x.ID,
                CurrencyName = x.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == languageId) != null ?
                x.BaseInfoTranslates.First(x => x.LanguageId == languageId).Name : x.Name,
            }).First(x => x.ID == CurrentCurrencyId);
        string CurrentCurrencyName = BaseInfo.CurrencyName;

        var qryDocumentDetails = _context.DocumentDetailses.Where(x => x.UserInfoId == Request.UserId)
                .Select(DD => new GetAllPersonsAccountDto
                {
                    DocumentType=DD.Document.BaseInfo.Name,
                    Date = DD.Document.Date,
                    AccountingHeadId = DD.AccountingHeadId,
                    Number = DD.Document.Number,
                    AccountHeadCode = DD.AccountingHead.Code,
                    AccountHeadName = DD.AccountingHead.Name,
                    FullName = DD.UserInfo != null ? DD.UserInfo.FirstName + " " + DD.UserInfo.LastName : "",
                    Description = DD.Document.Comment,
                    DetailsDescription = DD.Description,
                    Creditor = DD.CreditorAmount,
                    Debtor = DD.DebtorAmount,
                    FactorCode = DD.Document.FactorCode,
                    factorType = DD.Document.factorType,
                    RecordId = DD.Document.RecordId,
                    OrderForReport = DD.OrderForReport
                }).OrderBy(x => x.FactorCode).ThenBy(x=>x.OrderForReport).AsQueryable();

        //List<clsAccountingHeadDefaultForReciepts>? lstAccountingHeadDefaultForReciept =
        //    _context.AccountingHeadDefaultForRecieptses.Include(x => x.QuestionSetting)
        //        .Where(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSDCC" || x.QuestionSetting.Abbreviation.ToUpper() == "CAHSDCD").ToList();

        //if (lstAccountingHeadDefaultForReciept != null)
        //{
        //    if (lstAccountingHeadDefaultForReciept.Count != 0)
        //    {
        //        if (lstAccountingHeadDefaultForReciept.Count == 1)
        //        {
        //            qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId == lstAccountingHeadDefaultForReciept.First().AccountingHeadId);
        //        }
        //        else if (lstAccountingHeadDefaultForReciept.Count == 2)
        //        {
        //            qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId == lstAccountingHeadDefaultForReciept.First().AccountingHeadId
        //                                            || x.AccountingHeadId == lstAccountingHeadDefaultForReciept.Last().AccountingHeadId);
        //        }
        //    }
        //}


        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("5EEBE03A-F89B-4E92-9C29-9B40E1D30A89")); // اسناد پرداختنی
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("3B13EE4C-479C-4D0C-B4E5-08641D70552C")); // اسناد در جریان وصول
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("670BE112-2699-4795-BF41-A9E0C3B757D1")); // اسناد دریافتنی صندوق
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("a6a33862-0b07-4a51-b7b2-a6eb87ad0a8f")); // موجودی کالا
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("0353bc07-6778-4460-a444-4db3963bbf34")); // فروش
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("7f05d7d7-168c-4d2e-a192-65ea8ca2de4b")); // تخفیفات نقدی فروش
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("6C7E8187-F42F-48D3-B455-482B8554D1EC")); //بیمه پرداختنی20درصد
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("5674F374-A3BE-4486-90F4-66E72B32F0EC")); //بیمه پرداختنی3درصد
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("4CE655E0-4ECD-4FED-9D4F-FF92336E0EE1")); //هزینه پورسانت
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("86E07293-D475-4E3B-A3A9-0179194CD869")); //هزینه پورسانت محاسبه شده
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("FA05EA20-E790-4798-9D27-A6154016D290")); //هزینه ایاب و ذهاب برون شهری ویزیتور
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("13126DEE-8BCC-4437-9319-0C7D4AFC62BE")); // چکهای امانی ما نزد دیگران 
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("D94E5ED6-62DA-411E-A72A-7FC6A1DDF878"));//طرف حسابهای انتظامی به عهده شرکت
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("2FE7ECC9-8F71-461C-90A6-7C7F1B29365D"));//هزینه حمل ونقل
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("6E25950F-5526-4661-BB8A-9D0B7F2488D0"));//ملی_شهدا
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("01E6E66A-ED14-4B0B-BA55-DAF578A37477"));//صندوق_1
        qryDocumentDetails = qryDocumentDetails.Where(x => x.AccountingHeadId != Guid.Parse("296A472F-F216-4E6B-A386-A35BE70F1226"));//تجارت_مردوخ


        if (Request.StartDate != null)
        {
            qryDocumentDetails = qryDocumentDetails.Where(x => x.Date >= Request.StartDate);
        }
        if (Request.EndDate != null)
        {
            qryDocumentDetails = qryDocumentDetails.Where(x => x.Date <= Request.EndDate);
        }

        List<GetAllPersonsAccountDto> GetAllPersonsAccount = qryDocumentDetails.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
        decimal dAllDebtorCurrent = GetAllPersonsAccount.Sum(x => x.Debtor);
        decimal dAllCreditorCurrent = GetAllPersonsAccount.Sum(x => x.Creditor);

        List<GetAllPersonsAccountDto> lstSellFactor = GetAllPersonsAccount.Where(x => x.FactorCode != null && x.factorType == FactorType.SellFactor).ToList();


        var lstGetAllPersonsAccount = qryDocumentDetails.ToPaged(1, (Request.Page - 1) * Request.PageSize, out rowsCount1).ToList();

        List<GetAllPersonsAccountDto> lstAllPersonsAccountSellFactor = GetAllPersonsAccount.Where(x => x.factorType == FactorType.SellFactor).ToList();
        List<Guid?> lstAllPersonsAccountSellFactorIds = lstAllPersonsAccountSellFactor.Select(x => x.RecordId).ToList();
        List<clsSellFactor> lstSellFactors1 = _context.SellFactors.Where(x => lstAllPersonsAccountSellFactorIds.Contains(x.ID)).ToList();
        foreach (var item in GetAllPersonsAccount)
        {
            if (item.factorType == FactorType.SellFactor)
            {
                clsSellFactor? SellFactor1 = lstSellFactors1.FirstOrDefault(x => x.ID == item.RecordId);
                if (SellFactor1 != null)
                {
                    DateTime RecieptDate = lstSellFactors1.First(x => x.ID == item.RecordId).RecieptDate;
                    item.ReceiptDate = RecieptDate;
                }
            }
        }

        List<GetAllPersonsAccountDto> lstAllPersonsAccountStoreHouseReceipt = GetAllPersonsAccount.Where(x => x.factorType == FactorType.StoreHouseReciept).ToList();
        List<Guid?> lstAllPersonsAccountStoreHouseRecieptIds = lstAllPersonsAccountStoreHouseReceipt.Select(x => x.RecordId).ToList();
        List<clsStoreHouseReceipt> lstStoreHouseReciepts = _context.StoreHouseReceipts.Where(x => lstAllPersonsAccountStoreHouseRecieptIds.Contains(x.ID)).ToList();
        foreach (var item in GetAllPersonsAccount)
        {
            if (item.factorType == FactorType.StoreHouseReciept)
            {
                DateTime RecieptDate = lstStoreHouseReciepts.First(x => x.ID == item.RecordId).ReceiptDate;
                item.ReceiptDate = RecieptDate;
            }
        }

        decimal dAllDebtor = lstGetAllPersonsAccount.Sum(x => x.Debtor);
        decimal dAllCreditor = lstGetAllPersonsAccount.Sum(x => x.Creditor);

        List<ResultGetAllPMInsertedInSFDto> lstPMInsertedInSellFactor = new List<ResultGetAllPMInsertedInSFDto>();
        List<ResultGetAllProductModelStoreHouseReceiptDto> lstPMInStoreHouseReceipt = new List<ResultGetAllProductModelStoreHouseReceiptDto>();

        if (Request.IsViewDetails)
        {
            GetAllProductModelInsertedInSellFactorService getAllProductModelInsertedInSellFactor = new GetAllProductModelInsertedInSellFactorService(_context, _httpContextAccessor);
            List<clsSellFactor> lstSellFactors = _context.SellFactors.Where(x => x.BuyerId == Request.UserId && lstSellFactor.Select(SF => SF.FactorCode).Contains(x.Code)).ToList();


            if (lstSellFactors.Count != 0)
            {
                List<AllPMInsertedInSFDto> lstPMInsertedInSF = new List<AllPMInsertedInSFDto>();
                foreach (var item in lstSellFactors)
                {
                    RequestGetAllProductModelInsertedInSellFactorDto request = new RequestGetAllProductModelInsertedInSellFactorDto
                    {
                        SellFactorId = item.ID
                    };
                    ResultDto<ResultGetAllPMInsertedInSFDto> result1 = getAllProductModelInsertedInSellFactor.GetAllProductModelInsertedInSellFactor(request);
                    if (result1.IsSuccess)
                    {
                        lstPMInsertedInSellFactor.Add(result1.Data);
                    }
                }
            }

            List<GetAllPersonsAccountDto> lstStoreHouseReceipts = GetAllPersonsAccount.Where(x => x.FactorCode != null && x.factorType == FactorType.StoreHouseReciept).ToList();

            GetAllProductModelStoreHouseReceiptWithoutParameterService getAllProductModelStoreHouseReceiptWithoutParameter = new GetAllProductModelStoreHouseReceiptWithoutParameterService(_context, _httpContextAccessor);
            List<clsStoreHouseReceipt> lstStoreHouseReceipt = _context.StoreHouseReceipts.Where(x => x.UserInfoId == Request.UserId && lstStoreHouseReceipts.Select(SR => SR.FactorCode).Contains(x.Code)).ToList();

            if (lstStoreHouseReceipts.Count != 0)
            {
                List<AllProductModelStoreHouseReceiptDto> lstPMInsertedInSR = new List<AllProductModelStoreHouseReceiptDto>();
                foreach (var item in lstStoreHouseReceipt)
                {
                    RequestGetAllProductModelStoreHouseReceiptWithoutParameterDto request = new RequestGetAllProductModelStoreHouseReceiptWithoutParameterDto
                    {
                        StoreHouseReceiptId = item.ID
                    };
                    ResultDto<ResultGetAllProductModelStoreHouseReceiptDto> result1 = getAllProductModelStoreHouseReceiptWithoutParameter.GetAllProductModelStoreHouseReceipt(request);
                    if (result1.IsSuccess)
                    {
                        lstPMInStoreHouseReceipt.Add(result1.Data);
                    }
                }
            }
        }

        var qryDocumentDetails1 = _context.DocumentDetailses.Where(x => x.UserInfoId == Request.UserId).AsQueryable();
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("5EEBE03A-F89B-4E92-9C29-9B40E1D30A89")); // اسناد پرداختنی
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("3B13EE4C-479C-4D0C-B4E5-08641D70552C")); // اسناد در جریان وصول
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("670BE112-2699-4795-BF41-A9E0C3B757D1")); // اسناد دریافتنی صندوق
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("a6a33862-0b07-4a51-b7b2-a6eb87ad0a8f")); // موجودی کالا
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("0353bc07-6778-4460-a444-4db3963bbf34")); // فروش
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("7f05d7d7-168c-4d2e-a192-65ea8ca2de4b")); // تخفیفات نقدی فروش
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("6C7E8187-F42F-48D3-B455-482B8554D1EC")); //بیمه پرداختنی20درصد
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("5674F374-A3BE-4486-90F4-66E72B32F0EC")); //بیمه پرداختنی3درصد
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("4CE655E0-4ECD-4FED-9D4F-FF92336E0EE1")); //هزینه پورسانت
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("86E07293-D475-4E3B-A3A9-0179194CD869")); //هزینه پورسانت محاسبه شده
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("FA05EA20-E790-4798-9D27-A6154016D290")); //هزینه ایاب و ذهاب برون شهری ویزیتور
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("13126DEE-8BCC-4437-9319-0C7D4AFC62BE")); // چکهای امانی ما نزد دیگران 
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("D94E5ED6-62DA-411E-A72A-7FC6A1DDF878"));//طرف حسابهای انتظامی به عهده شرکت
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("2FE7ECC9-8F71-461C-90A6-7C7F1B29365D"));//هزینه حمل ونقل
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("6E25950F-5526-4661-BB8A-9D0B7F2488D0"));//ملی_شهدا
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("01E6E66A-ED14-4B0B-BA55-DAF578A37477"));//صندوق_1
        qryDocumentDetails1 = qryDocumentDetails1.Where(x => x.AccountingHeadId != Guid.Parse("296A472F-F216-4E6B-A386-A35BE70F1226"));//تجارت_مردوخ

        var lstGetAllPersonsAccount1 = qryDocumentDetails1.ToList();
        decimal dAllDebtorCurrentUser = lstGetAllPersonsAccount1.Sum(x => x.DebtorAmount);
        decimal dAllCreditorCurrentUser = lstGetAllPersonsAccount1.Sum(x => x.CreditorAmount);

        decimal DifferenceAmount = dAllDebtorCurrentUser - dAllCreditorCurrentUser;
        string strDiagnosis = "";
        if (DifferenceAmount < 0)
        {
            DifferenceAmount *= -1;
            strDiagnosis = "Credit";
        }
        else
        {
            strDiagnosis = "Debt";
        }

        ResultGetAllPersonsAccountDto result = new ResultGetAllPersonsAccountDto
        {
            AllPersonsAccount = GetAllPersonsAccount,
            AllPersonsSellFactor = lstPMInsertedInSellFactor,
            AllPersonsStorehouseReceiptFactor = lstPMInStoreHouseReceipt,
            AllDebtorLastPages = dAllDebtor,
            AllCreditorLastPages = dAllCreditor,
            AllCreditorCurrent = dAllCreditorCurrent,
            AllDebtorCurrent = dAllDebtorCurrent,
            DifferenceAmount = DifferenceAmount,
            Diagnosis = strDiagnosis,
            CurrentCurrencyName = CurrentCurrencyName
        };

        return new ResultDto<ResultGetAllPersonsAccountDto>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"the list was return correctly",
            Data = result,
            ListCount = rowsCount
        };
    }
}