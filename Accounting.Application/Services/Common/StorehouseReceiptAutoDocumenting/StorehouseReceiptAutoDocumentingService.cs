using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Domain.Entities.AccountingHead;


namespace Accounting.Application.Services.Common.StorehouseReceiptAutoDocumenting;

public class StorehouseReceiptAutoDocumentingService
{
    public static void StorehouseReceiptAutoDocumenting(IDataBaseContext _context, Guid StorehouseReceiptId, long DocNumber, Guid gCurrentId, DateTime dateTimeNow)
    {


            //var query = " SELECT tblStoreHouseReceipt.ID, tblStoreHouseReceipt.Code FROM  tblStoreHouseReceipt LEFT OUTER JOIN tblAccountingHeadStoreHouseReceipt ON tblStoreHouseReceipt.ID = tblAccountingHeadStoreHouseReceipt.StoreHouseReceiptId  where tblStoreHouseReceipt.ID = '75d0576f-f185-4ac7-9793-c5e352ea736e' ";
            //("select * from tblStoreHouseReceipt LEFT OUTER JOIN tblAccountingHeadStoreHouseReceipt ON tblStoreHouseReceipt.ID = tblAccountingHeadStoreHouseReceipt.StoreHouseReceiptId where tblStoreHouseReceipt.id='75d0576f-f185-4ac7-9793-c5e352ea736e'");
            //var result = _adoContext.ExecuteQuery(query);

            //List<clsAccountingHead> lstAccountingHead = _context.AccountingHeads.ToList();
           /*//clsStoreHouseReceipt storeHouseReceipt1 = _context.StoreHouseReceipts.FirstOrDefault(x=>x.ID == StorehouseReceiptId);


            /var aaa = " SELECT tblStoreHouseReceipt.ID,tblStoreHouseReceipt.IsDeleted as ss, tblStoreHouseReceipt.Code FROM  tblStoreHouseReceipt LEFT OUTER JOIN tblAccountingHeadStoreHouseReceipt ON tblStoreHouseReceipt.ID = tblAccountingHeadStoreHouseReceipt.StoreHouseReceiptId  where tblStoreHouseReceipt.ID = '75d0576f-f185-4ac7-9793-c5e352ea736e' ";

            ///("select * from tblStoreHouseReceipt LEFT OUTER JOIN tblAccountingHeadStoreHouseReceipt ON tblStoreHouseReceipt.ID = tblAccountingHeadStoreHouseReceipt.StoreHouseReceiptId where tblStoreHouseReceipt.id='75d0576f-f185-4ac7-9793-c5e352ea736e'");

            /var qq = _context.StoreHouseReceipts.FromSqlRaw(aaa).Select(x => new asas()

            /{

            /    ID = x.ID,

            /    Code = x.Code,

            /    IsDeleted = x.IsDeleted == null ? false : x.IsDeleted

            /});

            //

            //var storeHouseReceipt1 = (from StoreHouseReceipts in _context.StoreHouseReceipts
            //                          join AccountingHeadStoreHouseReceipts in _context.AccountingHeadStoreHouseReceipts
            //                          on StoreHouseReceipts.ID equals AccountingHeadStoreHouseReceipts.StoreHouseReceiptId
            //                          into Table1
            //                          from tbl1 in Table1.DefaultIfEmpty()
            //                          join StoreHouseReceiptPayingType in _context.BaseInfos
            //                          on StoreHouseReceipts.StoreHouseReceiptPayingTypeId equals StoreHouseReceiptPayingType.ID
            //                          join QuestionSetting in _context.QuestionSettings
            //                          on tbl1.QuestionSettingId equals QuestionSetting.ID
            //                          into Table2
            //                          from tbl2 in Table2.DefaultIfEmpty()
            //                          join StoreHouseReceiptPayingTypeMixeds in _context.StoreHouseReceiptPayingTypeMixeds
            //                          on tbl2.ID equals StoreHouseReceiptPayingTypeMixeds.StoreHouseReceiptId
            //                          into Table3
            //                          from tbl3 in Table3.DefaultIfEmpty()
            //                          join StoreHouseReceiptPayingTypeMixedChequePapers in _context.StoreHouseReceiptPayingTypeMixedChequePapers
            //                          on tbl3.ID equals StoreHouseReceiptPayingTypeMixedChequePapers.StorehouseReceiptPayingTypeMixedId
            //                          into Table4
            //                          from tbl4 in Table4.DefaultIfEmpty()
            //                          join AccountingHeadStoreHouseReceiptPayingTypeMixeds in _context.AccountingHeadStoreHouseReceiptPayingTypeMixeds
            //                          on tbl4.ID equals AccountingHeadStoreHouseReceiptPayingTypeMixeds.StoreHouseReceiptPayingTypeMixedId
            //                          into Table5
            //                          from tbl5 in Table5.DefaultIfEmpty()
            //                          join QuestionSetting1 in _context.QuestionSettings
            //                          on tbl5.QuestionSettingId equals QuestionSetting1.ID
            //                          into Table6
            //                          from tbl6 in Table6.DefaultIfEmpty()
            //                          join PayingType in _context.BaseInfos
            //                          on StoreHouseReceipts.StoreHouseReceiptPayingTypeId equals PayingType.ID
            //                          into Table7
            //                          from tbl7 in Table7.DefaultIfEmpty()
            //                          join carryPriceType in _context.BaseInfos
            //                          on StoreHouseReceipts.CarryPriceTypeId equals carryPriceType.ID
            //                          into Table8
            //                          from tbl8 in Table8.DefaultIfEmpty()
            //                          join StorehouseReceiptChequePapers in _context.StorehouseReceiptChequePapers
            //                          on StoreHouseReceipts.ID equals StorehouseReceiptChequePapers.StorehouseReceiptId
            //                          into Table9
            //                          from tbl9 in Table9.DefaultIfEmpty()
            //                          join ChequePaper in _context.ChequePapers
            //                          on tbl9.StorehouseReceiptId equals ChequePaper.ID
            //                          into Table10
            //                          from tbl10 in Table10.DefaultIfEmpty()
            //                          join ProductModelStoreHouseReceipts in _context.ProductModelStoreHouseReceipts
            //                          on StoreHouseReceipts.ID equals ProductModelStoreHouseReceipts.StoreHouseReceiptId
            //                          into Table11
            //                          from tbl11 in Table11.DefaultIfEmpty()
            //                          join ProductModel in _context.ProductModels
            //                          on tbl11.ProductModelId equals ProductModel.ID
            //                          into Table12
            //                          from tbl12 in Table12.DefaultIfEmpty()
            //                          join Product in _context.Products
            //                          on tbl12.ProductId equals Product.ID
            //                          into Table13
            //                          from tbl13 in Table13.DefaultIfEmpty()
            //                          join StoreHouseReceiptType in _context.BaseInfos
            //                          on StoreHouseReceipts.StorehouseReceiptTypeId equals StoreHouseReceiptType.ID
            //                          into Table15
            //                          from tbl15 in Table15.DefaultIfEmpty()
            //                          join TaxAndTollType in _context.BaseInfos
            //                          on tbl11.TaxAndTollTypeId equals TaxAndTollType.ID
            //                          into Table16
            //                          from tbl16 in Table16.DefaultIfEmpty()
            //                          join StoreHouseReceiptOtherCurrencies in _context.StoreHouseReceiptOtherCurrencies
            //                          on StoreHouseReceipts.ID equals StoreHouseReceiptOtherCurrencies.StoreHouseReceiptId
            //                          into Table17
            //                          from tbl17 in Table17.DefaultIfEmpty()
            //                          join UserInfo in _context.Users
            //                          on StoreHouseReceipts.UserInfoId equals UserInfo.Id
            //                          into Table18
            //                          from tbl18 in Table18.DefaultIfEmpty()
            //                          where StoreHouseReceipts.ID == StorehouseReceiptId
            //                          select new
            //                          {
            //                              StoreHouseReceipts.ID,
            //                              StoreHouseReceipts.Code,
            //                              StoreHouseReceipts.AccountingHeadStoreHouseReceipts,
            //                              StoreHouseReceipts.StoreHouseReceiptPayingType,
            //                              StoreHouseReceipts.StoreHouseReceiptPayingTypeMixeds,
            //                              StoreHouseReceipts.StoreHouseReceiptType,
            //                              StoreHouseReceipts.ProductModelStoreHouseReceipts,
            //                          }).ToList();

            //clsStoreHouseReceipt storeHouseReceipt = _context.StoreHouseReceipts
            //    .Include(x => x.OffOnStoreHouseReceiptType)
            //    .Include(x => x.carryPriceType)
            //    .Include(x => x.StoreHouseReceiptPayingType)
            //    .Include(x => x.StoreHouseReceiptType)
            //    .Include(x => x.StoreHouseReceiptOtherCurrencies)
            //    .Include(x => x.UserInfo)
            //    .Include(x => x.AccountingHeadStoreHouseReceipts).ThenInclude(x => x.QuestionSetting)
            //    .Include(x => x.StoreHouseReceiptPayingTypeMixeds).ThenInclude(x => x.StoreHouseReceiptPayingTypeMixedChequePapers)
            //    .Include(x => x.StoreHouseReceiptPayingTypeMixeds).ThenInclude(x => x.AccountingHeadStoreHouseReceiptPayingTypeMixeds)
            //    .Include(x => x.StoreHouseReceiptPayingTypeMixeds).ThenInclude(x => x.AccountingHeadStoreHouseReceiptPayingTypeMixeds).ThenInclude(x => x.QuestionSetting)
            //    .Include(x => x.StoreHouseReceiptPayingTypeMixeds).ThenInclude(x => x.PayingType)
            //    .Include(x => x.StorehouseReceiptChequePapers).ThenInclude(x => x.ChequePaper)
            //    .Include(x => x.ProductModelStoreHouseReceipts).ThenInclude(x => x.TaxAndTollType)
            //    .Include(x => x.ProductModelStoreHouseReceipts).ThenInclude(x => x.OffType)
            //    .Include(x => x.ProductModelStoreHouseReceipts).ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product)
            //    .FirstOrDefault(x => x.ID == StorehouseReceiptId);

            //var pr1 = _context.ProductModels.Where(x => x.ID == new Guid()).ToList();

            int OrderDebtor = 1;
            int OrderCreditor = 1000;

            var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
            var qry = _context.StoreHouseReceipts
                        .Include(x => x.ProductModelStoreHouseReceipts).ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product)
                        .Include(x => x.StorehouseReceiptChequePapers).ThenInclude(x => x.ChequePaper)
                        .Where(x => x.ID == StorehouseReceiptId)
                .Select(x => new StorehouseRecieptClass
                {
                    ID = x.ID,
                    Code = x.Code,
                    UserInfoId = x.UserInfoId,
                    UserInfo = x.UserInfo,
                    IsCarryPriceByOur = x.IsCarryPriceByOur,
                    carryPriceType = x.carryPriceType,
                    CarryPrice = x.CarryPrice,
                    OffOnStoreHouseReceipt = x.OffOnStoreHouseReceipt,
                    OffOnStoreHouseReceiptTypeId = x.OffOnStoreHouseReceiptTypeId,
                    OffOnStoreHouseReceiptType = x.OffOnStoreHouseReceiptType,
                    OffOnStoreHouseReceiptTypeName = x.OffOnStoreHouseReceiptType.Name,
                    StoreHouseReceiptType = x.StoreHouseReceiptType,
                    StoreHouseReceiptPayingTypeId = x.StoreHouseReceiptPayingTypeId,
                    StoreHouseReceiptPayingType = x.StoreHouseReceiptPayingType,
                    DocumentNumber = x.DocumentNumber,
                    NumOfDoc = x.NumOfDoc,
                    ProductModelStoreHouseReceipts = x.ProductModelStoreHouseReceipts,
                    AccountingHeadStoreHouseReceipts = x.AccountingHeadStoreHouseReceipts.ToList(),
                    StoreHouseReceiptPayingTypeMixeds = x.StoreHouseReceiptPayingTypeMixeds.Select(PT => new clsStoreHouseReceiptPayingTypeMixed
                    {
                        PayingType = PT.PayingType,
                        ValuePrice = PT.ValuePrice,
                        NumOfDoc = PT.NumOfDoc,
                        AccountingHeadStoreHouseReceiptPayingTypeMixeds = PT.AccountingHeadStoreHouseReceiptPayingTypeMixeds.ToList(),
                        StoreHouseReceiptPayingTypeMixedChequePapers = PT.StoreHouseReceiptPayingTypeMixedChequePapers.ToList()
                    }).ToList(),
                    StoreHouseReceiptOtherCurrencies = x.StoreHouseReceiptOtherCurrencies.ToList(),
                    StorehouseReceiptChequePapers = x.StorehouseReceiptChequePapers.ToList()
                }).AsQueryable();

            StorehouseRecieptClass storeHouseReceipt = qry.FirstOrDefault();
            if (storeHouseReceipt != null)
            {
                string UserFullName = "";
                List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefaultForRecieptses = _context.AccountingHeadDefaultForRecieptses.Include(x => x.QuestionSetting).ToList();

                clsBaseInfo BaseInfo = AllBaseInfo
                    .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").FirstOrDefault();

                Guid DocumentTypeId = BaseInfo.ID;
                bool blnCheck = true;
                long number = 0;
                if (DocNumber != 0)
                {
                    number = DocNumber;
                }
                else
                {
                    if (storeHouseReceipt.DocumentNumber != null && storeHouseReceipt.DocumentNumber != 0)
                    {
                        blnCheck = _context.Documents.Any(x => x.Number == storeHouseReceipt.DocumentNumber);
                        number = storeHouseReceipt.DocumentNumber.Value;
                    }
                    if (blnCheck)
                    {
                        clsDocument lastDocument = _context.Documents.OrderByDescending(x => x.Number).FirstOrDefault();
                        if (lastDocument != null)
                            number = lastDocument.Number + 1;
                        else
                            number = 1;
                    }
                }
                if (storeHouseReceipt.UserInfo == null)
                {
                    var UserInfo = _context.UserIdentities.Include(x => x.UserInfo).Where(x => x.UserInfoId == storeHouseReceipt.UserInfoId)
                        .Select(x => new
                        {
                            FullName = x.UserInfo.FirstName + " " + x.UserInfo.LastName
                        }).FirstOrDefault();
                    UserFullName = UserInfo.FullName;
                }
                else
                {
                    UserFullName = storeHouseReceipt.UserInfo.FirstName + " " + storeHouseReceipt.UserInfo.LastName;
                }

                clsDocument document = new clsDocument
                {
                    Comment = "سند حواله انبار به شماره " + storeHouseReceipt.Code + " خرید از "
                        + UserFullName,
                    factorType = FactorType.StoreHouseReciept,
                    RecordId = storeHouseReceipt.ID,
                    CreatorId = gCurrentId,
                    Date = dateTimeNow,
                    Type = DocumentTypeId,
                    IsTemp = false,
                    Number = number,
                    FactorCode = storeHouseReceipt.Code,
                    IsDeleted = false,
                    InsertDateTime = dateTimeNow,
                    review = 1
                };
                _context.Documents.Add(document);

                Guid currentAccountingHeadId = Guid.NewGuid();
                decimal dAllPriceOfProductModel = 0;
                bool checkDivideCarryPriceBetweenProducts = false;
                //decimal dCarryPriceOffOnePM = 0;
                //if (storeHouseReceipt.IsCarryPriceByOur)
                //{
                //    string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                //    ///در صورتی که سند حسابداری هزینه حمل بصورت جدا ثبت نگردد و هزینه حمل در بین محصولات فاکتور تقسیم گردد
                //    if (CarryPriceType.ToLower() == "divide between products" || CarryPriceType == "")
                //    {
                //        checkDivideCarryP//riceBetweenProducts = true;
                //        //        //        long AllProductCountInSHR = 0;
                //        //        //        ///کل اقلام موجود در فاکتور جمع میگردد تا هزینه حمل هر کدام از محصولات بدست آید
                //        //        //        foreach (var item in storeHouseReceipt.ProductModelStoreHouseReceipts)
                //        //        //        {
                //        //        //            AllProductCountInSHR += item.AllCount;
                //        //        //        }
                //        //        //        dCarryPriceOffOnePM = storeHouseReceipt.CarryPrice / AllProductCountInSHR;
                //    }
                //}
                //else
                //{

                //}

                string PayingType = storeHouseReceipt.StoreHouseReceiptPayingType.Name.ToLower();
                switch (PayingType)
                {
                    ///بستانکار
                    case "creditor":
                        {
                            ///
                            ///طرف بدهکار
                            ///کل اقلام موجود در فاکتور بایستی بدهکار شوند
                            //long order = 2;
                            decimal dAllTaxAndToll = 0;
                            foreach (var item in storeHouseReceipt.ProductModelStoreHouseReceipts)
                            {
                                decimal CarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                                string ProductName = item.ProductModel.Product.Name;
                                string ProductModelName = item.ProductModel.Name;
                                string PAndPM_Name = ProductName + " - " + ProductModelName;
                                //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                                decimal dPriceOfEverProductModel = item.BuyPrice * item.AllCount;
                                decimal dPriceOfEverProductModelWithCarryPrice = 0;
                                if (item.Off != 0)
                                {
                                    if (item.OffType.Name == "%")
                                    {
                                        dPriceOfEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                                    }
                                    else if (item.OffType.Name.ToLower() == "currency")
                                    {
                                        dPriceOfEverProductModel -= item.Off;
                                    }
                                }
                                //مجموع کل بایستی بدون مالیات و هزینه حمل جمع گردد
                                //فقط تخفیف بایستی کسر گردد
                                dAllPriceOfProductModel += dPriceOfEverProductModel;

                                dPriceOfEverProductModelWithCarryPrice = dPriceOfEverProductModel;
                                if (checkDivideCarryPriceBetweenProducts)
                                {
                                    dPriceOfEverProductModelWithCarryPrice += CarryPrice; //item.AllCount * dCarryPriceOffOnePM;
                                }

                                //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR1 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                                //                     && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").ToList();

                                //currentAccountingHeadId =
                                //    lstAHSHR1.Count != 0 ?
                                //    lstAHSHR1.Single().AccountingHeadId :
                                //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;

                                currentAccountingHeadId =
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                                clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = 1
                                };
                                documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                documentDetails1.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                                    "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                                //در صورتی هزینه حمل بر عهده خریدار باشد
                                if (storeHouseReceipt.IsCarryPriceByOur)
                                {
                                    string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                                    ///بدهکار
                                    ///در صورتی که هزینه حمل، بین محصولات تقسیم شود
                                    if (CarryPriceType.ToLower() == "divide between products")
                                        documentDetails1.DebtorAmount = dPriceOfEverProductModelWithCarryPrice;
                                    else
                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetails1.DebtorAmount = dPriceOfEverProductModel;
                                }
                                //در صورتی که هزینه حمل بر عهده فروشنده باشد
                                else
                                    documentDetails1.DebtorAmount = dPriceOfEverProductModel;
                                documentDetails1.CreditorAmount = 0;
                                documentDetails1.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetails1);
                                ///بدهکار
                                ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                                if (item.HasTaxAndToll)
                                {
                                    decimal dTaxAndToll = 0;
                                    string AnswerValueTypeName = item.TaxAndTollType.Name; //_context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;
                                    decimal? dToll = item.TollValue; //_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                    decimal? dTax = item.TaxValue; //_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
                                    if (AnswerValueTypeName == "%")
                                    {
                                        if (dToll != null)
                                            dTaxAndToll += dPriceOfEverProductModel * (dToll.Value / 100);
                                        if (dTax != null)
                                            dTaxAndToll += dPriceOfEverProductModel * (dTax.Value / 100);
                                    }
                                    else if (AnswerValueTypeName.ToLower() == "currency")
                                    {
                                        if (dToll != null)
                                            dTaxAndToll += dToll.Value;
                                        if (dTax != null)
                                            dTaxAndToll += dTax.Value;
                                    }
                                    currentAccountingHeadId =
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATD").AccountingHeadId;
                                    clsDocumentDetails documentDetailsTaxAndToll2 = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow,
                                        Review = 1
                                    };
                                    documentDetailsTaxAndToll2.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsTaxAndToll2.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> خرید از " + UserFullName + "</span></div>" +
                                    "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                                    documentDetailsTaxAndToll2.DebtorAmount = dTaxAndToll;
                                    documentDetailsTaxAndToll2.CreditorAmount = 0;
                                    documentDetailsTaxAndToll2.Order = OrderDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsTaxAndToll2);

                                    dAllTaxAndToll += dTaxAndToll;
                                    dAllPriceOfProductModel += dTaxAndToll;
                                }
                            }

                            ///مجموع کل مالیات بستانکار میشود
                            //currentAccountingHeadId =
                            //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC") ?
                            //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC").AccountingHeadId :
                            //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC").AccountingHeadId;
                            //clsDocumentDetails documentDetails3 = new clsDocumentDetails
                            //{
                            //    DocumentId = document.ID,
                            //    CreatorId = gCurrentId,
                            //    UserInfoId = null,
                            //    InsertDateTime = dateTimeNow
                            //};
                            //documentDetails3.AccountingHeadId = currentAccountingHeadId;
                            //documentDetails3.Description =
                            //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            //    "<div><span>" + UserFullName + "</span></div>" +
                            //    "<div><span> جمع کل مالیات و ارزش افزوده " + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                            //documentDetails3.CreditorAmount = dAllTaxAndToll;
                            //documentDetails3.DebtorAmount = 0;
                            //documentDetails3.Order = order++;
                            //_context.DocumentDetailses.Add(documentDetails3);

                            ////میزان تخفیف برروی فاکتور از هزینه کل کسر میشود
                            if (storeHouseReceipt.OffOnStoreHouseReceipt != 0)
                            {
                                decimal dOffOnStoreHouseReceipt = 0;
                                string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                                if (offOnStoreHouseReceiptTypeName == "%")
                                {
                                    dOffOnStoreHouseReceipt = dAllPriceOfProductModel * (storeHouseReceipt.OffOnStoreHouseReceipt / 100);
                                    dOffOnStoreHouseReceipt = Math.Round(dOffOnStoreHouseReceipt);
                                }
                                else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                    dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;

                                dAllPriceOfProductModel -= dOffOnStoreHouseReceipt;

                                //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR1 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                                //            && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").ToList();

                                //currentAccountingHeadId =
                                //    lstAHSHR1.Count != 0 ?
                                //    lstAHSHR1.Single().AccountingHeadId :
                                //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;

                                ///سند آن بایستی در بستانکاری ثبت گردد
                                currentAccountingHeadId =
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC") ?
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId;
                                clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = 1
                                };
                                documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                documentDetails1.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت تخفیف روی حواله خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                                documentDetails1.DebtorAmount = 0;
                                documentDetails1.CreditorAmount = dOffOnStoreHouseReceipt;
                                documentDetails1.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetails1);
                            }

                            ///وقتی هزینه حمل برعهده فروشنده است
                            if (!storeHouseReceipt.IsCarryPriceByOur)
                            {
                                //string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                                ///بدهکار
                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                //if (CarryPriceType.ToLower() == "be calculated separately")
                                //{
                                //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR1 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                                //        && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").ToList();

                                //currentAccountingHeadId =
                                //    lstAHSHR1.Count != 0 ?
                                //    lstAHSHR1.Single().AccountingHeadId :
                                //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;

                                ////هزینه حمل بدهکار میشود
                                //if (storeHouseReceipt.CarryPrice != 0)
                                //{
                                //    currentAccountingHeadId =
                                //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                                //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                                //        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                                //    clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                //    {
                                //        DocumentId = document.ID,
                                //        CreatorId = gCurrentId,
                                //        UserInfoId = null,
                                //        InsertDateTime = dateTimeNow
                                //    };
                                //    documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                //    documentDetails1.Description =
                                //        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                //        "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                //        "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                //    documentDetails1.DebtorAmount = storeHouseReceipt.CarryPrice;
                                //    documentDetails1.CreditorAmount = 0;
                                //    documentDetails1.Order = OrderDebtor++;
                                //    _context.DocumentDetailses.Add(documentDetails1);

                                //    ////هزینه حمل بستانکار میشود
                                //    currentAccountingHeadId =
                                //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC") ?
                                //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId :
                                //        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                                //    clsDocumentDetails documentDetails2 = new clsDocumentDetails
                                //    {
                                //        DocumentId = document.ID,
                                //        CreatorId = gCurrentId,
                                //        UserInfoId = null,
                                //        InsertDateTime = dateTimeNow
                                //    };
                                //    documentDetails2.AccountingHeadId = currentAccountingHeadId;
                                //    documentDetails2.Description =
                                //        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                //        "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                //        "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                //    documentDetails2.DebtorAmount = 0;
                                //    documentDetails2.CreditorAmount = storeHouseReceipt.CarryPrice;
                                //    documentDetails2.Order = OrderCreditor++;
                                //    _context.DocumentDetailses.Add(documentDetails2);
                                //}
                                //dAllPriceOfProductModel += storeHouseReceipt.CarryPrice;
                                //}
                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت نگردد
                                //else
                                //{
                                //    ////هزینه حمل بستانکار میشود
                                //    if (storeHouseReceipt.CarryPrice != 0)
                                //    {
                                //        currentAccountingHeadId =
                                //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC") ?
                                //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId :
                                //        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                                //        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                //        {
                                //            DocumentId = document.ID,
                                //            CreatorId = gCurrentId,
                                //            UserInfoId = null,
                                //            InsertDateTime = dateTimeNow
                                //        };
                                //        documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                //        documentDetails1.Description =
                                //            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                //            "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                //            "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                //        documentDetails1.DebtorAmount = storeHouseReceipt.CarryPrice;
                                //        documentDetails1.CreditorAmount = 0;
                                //        documentDetails1.Order = OrderDebtor++;
                                //        _context.DocumentDetailses.Add(documentDetails1);
                                //    }
                                //}
                            }
                            ///وقتی هزینه حمل برعهده خریدار است
                            else
                            {
                                ////هزینه حمل بدهکار میشود
                                if (storeHouseReceipt.CarryPrice != 0)
                                {
                                    currentAccountingHeadId =
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                                    clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = storeHouseReceipt.UserInfoId,
                                        InsertDateTime = dateTimeNow,
                                        Review = 1
                                    };
                                    documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                    documentDetails1.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                    documentDetails1.DebtorAmount = storeHouseReceipt.CarryPrice;
                                    documentDetails1.CreditorAmount = 0;
                                    documentDetails1.Order = OrderDebtor++;
                                    _context.DocumentDetailses.Add(documentDetails1);

                                    ////هزینه حمل بستانکار میشود
                                    currentAccountingHeadId =
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC") ?
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                                    clsDocumentDetails documentDetails2 = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = storeHouseReceipt.UserInfoId,
                                        InsertDateTime = dateTimeNow,
                                        Review = 1
                                    };
                                    documentDetails2.AccountingHeadId = currentAccountingHeadId;
                                    documentDetails2.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                    documentDetails2.DebtorAmount = 0;
                                    documentDetails2.CreditorAmount = storeHouseReceipt.CarryPrice;
                                    documentDetails2.Order = OrderCreditor++;
                                    _context.DocumentDetailses.Add(documentDetails2);
                                }
                                //dAllPriceOfProductModel += storeHouseReceipt.CarryPrice;
                            }
                            /////
                            ///طرف بستانکار
                            ///جمع کل فاکتور بستانکار میشود
                            //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR =
                            //    _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                            //                    && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").ToList();

                            //currentAccountingHeadId =
                            //lstAHSHR.Count != 0 ?
                            //lstAHSHR.Single().AccountingHeadId :
                            //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;

                            currentAccountingHeadId =
                            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP") ?
                            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId :
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;
                            clsDocumentDetails documentDetails = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = storeHouseReceipt.UserInfoId,
                                InsertDateTime = dateTimeNow,
                                Review = 1
                            };
                            documentDetails.AccountingHeadId = currentAccountingHeadId;
                            documentDetails.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            ///بایستی بدون هزینه به حساب فروشنده ثبت گردد
                            documentDetails.CreditorAmount = dAllPriceOfProductModel;
                            documentDetails.DebtorAmount = 0;
                            documentDetails.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetails);
                            break;
                        }
                    ///نقد - کارت به کارت - کارت خوان - چک
                    case "cash":
                    case "pos":
                    case "carttocart":
                    case "cheque":
                        {
                            //long order = 4;
                            string strCreditorText = "";
                            string strDebtorText = "";
                            if (PayingType == "cash")
                            {
                                strCreditorText = "CAHSRCPCASHT";
                                strDebtorText = "CAHSRDPCASHT";
                            }
                            else if (PayingType == "pos")
                            {
                                strCreditorText = "CAHSRCPPOST";
                                strDebtorText = "CAHSRDPPOST";
                            }
                            else if (PayingType == "carttocart")
                            {
                                strCreditorText = "CAHSRCPSENDCT";
                                strDebtorText = "CAHSRDPSENDCT";
                            }
                            else if (PayingType == "cheque")
                            {
                                strCreditorText = "CAHSRCPCHEQUET";
                                strDebtorText = "CAHSRDPCHEQUET";
                                //if (storeHouseReceipt.StorehouseReceiptChequePapers != null)
                                //{
                                //    order += storeHouseReceipt.StorehouseReceiptChequePapers.Count - 1;
                                //}
                            }
                            /////////////////////////
                            /////////////////////////طرف بدهکار
                            /////////////////////////کل اقلام موجود در فاکتور بایستی بدهکار شوند
                            //////////////////////foreach (var item in storeHouseReceipt.ProductModelStoreHouseReceipts)
                            //////////////////////{
                            //////////////////////    decimal CarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                            //////////////////////    string ProductName = item.ProductModel.Product.Name;
                            //////////////////////    string ProductModelName = item.ProductModel.Name;
                            //////////////////////    string PAndPM_Name = ProductName + " - " + ProductModelName;
                            //////////////////////    //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                            //////////////////////    decimal dPriceOfEverProductModel = item.BuyPrice * item.AllCount;
                            //////////////////////    decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                            //////////////////////    if (item.Off != 0)
                            //////////////////////    {
                            //////////////////////        if (item.OffType.Name == "%")
                            //////////////////////        {
                            //////////////////////            dPriceOfEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                            //////////////////////        }
                            //////////////////////        else if (item.OffType.Name.ToLower() == "currency")
                            //////////////////////        {
                            //////////////////////            dPriceOfEverProductModel -= item.Off;
                            //////////////////////        }
                            //////////////////////    }
                            //////////////////////    dPriceOfEverProductModelWithoutCarryPrice = dPriceOfEverProductModel;
                            //////////////////////    if (checkDivideCarryPriceBetweenProducts)
                            //////////////////////    {
                            //////////////////////        dPriceOfEverProductModel += CarryPrice; //item.AllCount * dCarryPriceOffOnePM;
                            //////////////////////    }

                            //////////////////////    //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR2 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                            //////////////////////    //        && x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).ToList();

                            //////////////////////    //currentAccountingHeadId =
                            //////////////////////    //    lstAHSHR2.Count != 0 ?
                            //////////////////////    //    lstAHSHR2.Single().AccountingHeadId :
                            //////////////////////    //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).AccountingHeadId;

                            //////////////////////    currentAccountingHeadId =
                            //////////////////////        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText) ?
                            //////////////////////        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).AccountingHeadId :
                            //////////////////////        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).AccountingHeadId;
                            //////////////////////    clsDocumentDetails documentDetailsTaxAndToll1 = new clsDocumentDetails
                            //////////////////////    {
                            //////////////////////        DocumentId = document.ID,
                            //////////////////////        CreatorId = gCurrentId,
                            //////////////////////        UserInfoId = storeHouseReceipt.UserInfoId,
                            //////////////////////        InsertDateTime = dateTimeNow
                            //////////////////////    };
                            //////////////////////    documentDetailsTaxAndToll1.AccountingHeadId = currentAccountingHeadId;
                            //////////////////////    documentDetailsTaxAndToll1.Description =
                            //////////////////////        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            //////////////////////        "<div><span> خرید " + item.ProductModel.Name + "</span></div>" +
                            //////////////////////        "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                            //////////////////////    documentDetailsTaxAndToll1.DebtorAmount = dPriceOfEverProductModel;
                            //////////////////////    documentDetailsTaxAndToll1.CreditorAmount = 0;
                            //////////////////////    documentDetailsTaxAndToll1.Order = order++;
                            //////////////////////    _context.DocumentDetailses.Add(documentDetailsTaxAndToll1);
                            //////////////////////    dAllPriceOfProductModel += dPriceOfEverProductModel;
                            //////////////////////    ///بدهکار
                            //////////////////////    ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                            //////////////////////    if (item.HasTaxAndToll)
                            //////////////////////    {
                            //////////////////////        decimal dTaxAndToll = 0;
                            //////////////////////        string AnswerValueTypeName = item.TaxAndTollType.Name;//_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CTATType".ToUpper()).AnswerValueType.Name;
                            //////////////////////        decimal? dToll = item.TollValue;//_context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                            //////////////////////        decimal? dTax = item.TaxValue;//_context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
                            //////////////////////        if (AnswerValueTypeName == "%")
                            //////////////////////        {
                            //////////////////////            if (dToll != null)
                            //////////////////////                dTaxAndToll += dPriceOfEverProductModelWithoutCarryPrice * (dToll.Value / 100);
                            //////////////////////            if (dTax != null)
                            //////////////////////                dTaxAndToll += dPriceOfEverProductModelWithoutCarryPrice * (dTax.Value / 100);
                            //////////////////////        }
                            //////////////////////        else if (AnswerValueTypeName.ToLower() == "currency")
                            //////////////////////        {
                            //////////////////////            if (dToll != null)
                            //////////////////////                dTaxAndToll += dToll.Value;
                            //////////////////////            if (dTax != null)
                            //////////////////////                dTaxAndToll += dTax.Value;
                            //////////////////////        }
                            //////////////////////        currentAccountingHeadId =
                            //////////////////////            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATD").AccountingHeadId;
                            //////////////////////        clsDocumentDetails documentDetailsTaxAndToll = new clsDocumentDetails
                            //////////////////////        {
                            //////////////////////            DocumentId = document.ID,
                            //////////////////////            CreatorId = gCurrentId,
                            //////////////////////            UserInfoId = storeHouseReceipt.UserInfoId,
                            //////////////////////            InsertDateTime = dateTimeNow
                            //////////////////////        };
                            //////////////////////        documentDetailsTaxAndToll.AccountingHeadId = currentAccountingHeadId;
                            //////////////////////        documentDetailsTaxAndToll.Description =
                            //////////////////////        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            //////////////////////        "<div><span> خرید از " + UserFullName + "</span></div>" +
                            //////////////////////        "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                            //////////////////////        documentDetailsTaxAndToll.DebtorAmount = dTaxAndToll;
                            //////////////////////        documentDetailsTaxAndToll.CreditorAmount = 0;
                            //////////////////////        documentDetailsTaxAndToll.Order = order++;
                            //////////////////////        _context.DocumentDetailses.Add(documentDetailsTaxAndToll);
                            //////////////////////        dAllPriceOfProductModel += dTaxAndToll;
                            //////////////////////    }
                            //////////////////////}
                            //////////////////////////بدهکار
                            //////////////////////////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                            //////////////////////if (storeHouseReceipt.OffOnStoreHouseReceipt != 0)
                            //////////////////////{
                            //////////////////////    decimal dOffOnStoreHouseReceipt = 0;
                            //////////////////////    string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                            //////////////////////    if (offOnStoreHouseReceiptTypeName == "%")
                            //////////////////////        dOffOnStoreHouseReceipt = dAllPriceOfProductModel * (storeHouseReceipt.OffOnStoreHouseReceipt / 100);
                            //////////////////////    else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                            //////////////////////        dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;

                            //////////////////////    //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR2 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                            //////////////////////    //            && x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).ToList();

                            //////////////////////    //currentAccountingHeadId =
                            //////////////////////    //    lstAHSHR2.Count != 0 ?
                            //////////////////////    //    lstAHSHR2.Single().AccountingHeadId :
                            //////////////////////    //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).AccountingHeadId;

                            //////////////////////    currentAccountingHeadId =
                            //////////////////////            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText) ?
                            //////////////////////            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).AccountingHeadId :
                            //////////////////////            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).AccountingHeadId;
                            //////////////////////    clsDocumentDetails documentDetailsOff = new clsDocumentDetails
                            //////////////////////    {
                            //////////////////////        DocumentId = document.ID,
                            //////////////////////        CreatorId = gCurrentId,
                            //////////////////////        UserInfoId = storeHouseReceipt.UserInfoId,
                            //////////////////////        InsertDateTime = dateTimeNow
                            //////////////////////    };
                            //////////////////////    documentDetailsOff.AccountingHeadId = currentAccountingHeadId;
                            //////////////////////    documentDetailsOff.Description =
                            //////////////////////    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            //////////////////////    "<div><span>" + UserFullName + "</span></div>" +
                            //////////////////////    "<div><span> بابت تخفیف روی حواله خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            //////////////////////    documentDetailsOff.DebtorAmount = dOffOnStoreHouseReceipt;
                            //////////////////////    documentDetailsOff.CreditorAmount = 0;
                            //////////////////////    documentDetailsOff.Order = order++;
                            //////////////////////    _context.DocumentDetailses.Add(documentDetailsOff);
                            //////////////////////}
                            //////////////////////if (storeHouseReceipt.IsCarryPriceByOur)
                            //////////////////////{
                            //////////////////////    string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                            //////////////////////    ///بدهکار
                            //////////////////////    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                            //////////////////////    if (CarryPriceType.ToLower() == "be calculated separately")
                            //////////////////////    {
                            //////////////////////        //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR2 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                            //////////////////////        //        && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").ToList();

                            //////////////////////        //currentAccountingHeadId =
                            //////////////////////        //    lstAHSHR2.Count != 0 ?
                            //////////////////////        //    lstAHSHR2.Single().AccountingHeadId :
                            //////////////////////        //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;

                            //////////////////////        currentAccountingHeadId =
                            //////////////////////            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                            //////////////////////            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                            //////////////////////            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                            //////////////////////        clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                            //////////////////////        {
                            //////////////////////            DocumentId = document.ID,
                            //////////////////////            CreatorId = gCurrentId,
                            //////////////////////            UserInfoId = storeHouseReceipt.UserInfoId,
                            //////////////////////            InsertDateTime = dateTimeNow
                            //////////////////////        };
                            //////////////////////        documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                            //////////////////////        documentDetailsCarry.Description =
                            //////////////////////            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            //////////////////////            "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                            //////////////////////            "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                            //////////////////////        documentDetailsCarry.DebtorAmount = storeHouseReceipt.CarryPrice;
                            //////////////////////        documentDetailsCarry.CreditorAmount = 0;
                            //////////////////////        documentDetailsCarry.Order = order;
                            //////////////////////        _context.DocumentDetailses.Add(documentDetailsCarry);
                            //////////////////////        dAllPriceOfProductModel += storeHouseReceipt.CarryPrice;
                            //////////////////////    }
                            //////////////////////}
                            ///
                            /// 
     /// 


     decimal dAllTaxAndToll = 0;
                            foreach (var item in storeHouseReceipt.ProductModelStoreHouseReceipts)
                            {
                                decimal CarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                                string ProductName = item.ProductModel.Product.Name;
                                string ProductModelName = item.ProductModel.Name;
                                string PAndPM_Name = ProductName + " - " + ProductModelName;
                                //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                                decimal dPriceOfEverProductModel = item.BuyPrice * item.AllCount;
                                decimal dPriceOfEverProductModelWithCarryPrice = 0;
                                if (item.Off != 0)
                                {
                                    if (item.OffType.Name == "%")
                                    {
                                        dPriceOfEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                                    }
                                    else if (item.OffType.Name.ToLower() == "currency")
                                    {
                                        dPriceOfEverProductModel -= item.Off;
                                    }
                                }
                                //مجموع کل بایستی بدون مالیات و هزینه حمل جمع گردد
                                //فقط تخفیف بایستی کسر گردد
                                dAllPriceOfProductModel += dPriceOfEverProductModel;

                                dPriceOfEverProductModelWithCarryPrice = dPriceOfEverProductModel;
                                if (checkDivideCarryPriceBetweenProducts)
                                {
                                    dPriceOfEverProductModelWithCarryPrice += CarryPrice; //item.AllCount * dCarryPriceOffOnePM;
                                }

                                currentAccountingHeadId =
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                                clsDocumentDetails documentDetails_1 = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = 1
                                };
                                documentDetails_1.AccountingHeadId = currentAccountingHeadId;
                                documentDetails_1.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                                    "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                                //در صورتی هزینه حمل بر عهده خریدار باشد
                                if (storeHouseReceipt.IsCarryPriceByOur)
                                {
                                    string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                                    ///بدهکار
                                    ///در صورتی که سند حسابداری هزینه حمل، بین محصولات تقسیم شود
                                    if (CarryPriceType.ToLower() == "divide between products")
                                        documentDetails_1.DebtorAmount = dPriceOfEverProductModelWithCarryPrice;
                                    else
                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetails_1.DebtorAmount = dPriceOfEverProductModel;
                                }
                                //در صورتی که هزینه حمل بر عهده فروشنده باشد
                                else
                                    documentDetails_1.DebtorAmount = dPriceOfEverProductModelWithCarryPrice;
                                documentDetails_1.CreditorAmount = 0;
                                documentDetails_1.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetails_1);
                                ///بدهکار
                                ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                                if (item.HasTaxAndToll)
                                {
                                    decimal dTaxAndToll = 0;
                                    string AnswerValueTypeName = item.TaxAndTollType.Name; //_context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;
                                    decimal? dToll = item.TollValue; //_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                    decimal? dTax = item.TaxValue; //_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
                                    if (AnswerValueTypeName == "%")
                                    {
                                        if (dToll != null)
                                            dTaxAndToll += dPriceOfEverProductModel * (dToll.Value / 100);
                                        if (dTax != null)
                                            dTaxAndToll += dPriceOfEverProductModel * (dTax.Value / 100);
                                    }
                                    else if (AnswerValueTypeName.ToLower() == "currency")
                                    {
                                        if (dToll != null)
                                            dTaxAndToll += dToll.Value;
                                        if (dTax != null)
                                            dTaxAndToll += dTax.Value;
                                    }
                                    currentAccountingHeadId =
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATD").AccountingHeadId;
                                    clsDocumentDetails documentDetailsTaxAndToll2 = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow,
                                        Review = 1
                                    };
                                    documentDetailsTaxAndToll2.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsTaxAndToll2.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> خرید از " + UserFullName + "</span></div>" +
                                    "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                                    documentDetailsTaxAndToll2.DebtorAmount = dTaxAndToll;
                                    documentDetailsTaxAndToll2.CreditorAmount = 0;
                                    documentDetailsTaxAndToll2.Order = OrderDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsTaxAndToll2);

                                    dAllTaxAndToll += dTaxAndToll;
                                    dAllPriceOfProductModel += dTaxAndToll;
                                }
                            }

                            ///مجموع کل مالیات بستانکار میشود
                            //currentAccountingHeadId =
                            //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC") ?
                            //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC").AccountingHeadId :
                            //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC").AccountingHeadId;
                            //clsDocumentDetails documentDetails3 = new clsDocumentDetails
                            //{
                            //    DocumentId = document.ID,
                            //    CreatorId = gCurrentId,
                            //    UserInfoId = null,
                            //    InsertDateTime = dateTimeNow
                            //};
                            //documentDetails3.AccountingHeadId = currentAccountingHeadId;
                            //documentDetails3.Description =
                            //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            //    "<div><span>" + UserFullName + "</span></div>" +
                            //    "<div><span> جمع کل مالیات و ارزش افزوده " + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                            //documentDetails3.CreditorAmount = dAllTaxAndToll;
                            //documentDetails3.DebtorAmount = 0;
                            //documentDetails3.Order = order++;
                            //_context.DocumentDetailses.Add(documentDetails3);

                            ////میزان تخفیف برروی فاکتور از هزینه کل کسر میشود
                            if (storeHouseReceipt.OffOnStoreHouseReceipt != 0)
                            {
                                decimal dOffOnStoreHouseReceipt = 0;
                                string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                                if (offOnStoreHouseReceiptTypeName == "%")
                                {
                                    dOffOnStoreHouseReceipt = dAllPriceOfProductModel * (storeHouseReceipt.OffOnStoreHouseReceipt / 100);
                                    dOffOnStoreHouseReceipt = Math.Round(dOffOnStoreHouseReceipt);
                                }
                                else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                    dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;

                                dAllPriceOfProductModel -= dOffOnStoreHouseReceipt;

                                ///سند آن بایستی در بستانکاری ثبت گردد
                                currentAccountingHeadId =
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC") ?
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId;
                                clsDocumentDetails documentDetailsOff = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = 1
                                };
                                documentDetailsOff.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsOff.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت تخفیف روی حواله خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                                documentDetailsOff.DebtorAmount = 0;
                                documentDetailsOff.CreditorAmount = dOffOnStoreHouseReceipt;
                                documentDetailsOff.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsOff);
                            }

                            ///وقتی هزینه حمل برعهده فروشنده است
                            if (!storeHouseReceipt.IsCarryPriceByOur)
                            {
                                //if (storeHouseReceipt.CarryPrice != 0)
                                //{
                                //    string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                                ///بدهکار
                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                //if (CarryPriceType.ToLower() == "be calculated separately")
                                //{
                                //    ////هزینه حمل بدهکار میشود
                                //    currentAccountingHeadId =
                                //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                                //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                                //        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                                //    clsDocumentDetails documentDetailsCarryPrice = new clsDocumentDetails
                                //    {
                                //        DocumentId = document.ID,
                                //        CreatorId = gCurrentId,
                                //        UserInfoId = null,
                                //        InsertDateTime = dateTimeNow
                                //    };
                                //    documentDetailsCarryPrice.AccountingHeadId = currentAccountingHeadId;
                                //    documentDetailsCarryPrice.Description =
                                //        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                //        "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                //        "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                //    documentDetailsCarryPrice.DebtorAmount = storeHouseReceipt.CarryPrice;
                                //    documentDetailsCarryPrice.CreditorAmount = 0;
                                //    documentDetailsCarryPrice.Order = OrderDebtor++;
                                //    _context.DocumentDetailses.Add(documentDetailsCarryPrice);

                                //    ////هزینه حمل بستانکار میشود
                                //    currentAccountingHeadId =
                                //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC") ?
                                //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId :
                                //        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                                //    clsDocumentDetails documentDetails2 = new clsDocumentDetails
                                //    {
                                //        DocumentId = document.ID,
                                //        CreatorId = gCurrentId,
                                //        UserInfoId = null,
                                //        InsertDateTime = dateTimeNow
                                //    };
                                //    documentDetails2.AccountingHeadId = currentAccountingHeadId;
                                //    documentDetails2.Description =
                                //        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                //        "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                //        "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                //    documentDetails2.DebtorAmount = 0;
                                //    documentDetails2.CreditorAmount = storeHouseReceipt.CarryPrice;
                                //    documentDetails2.Order = OrderCreditor++;
                                //    _context.DocumentDetailses.Add(documentDetails2);
                                //}
                                //dAllPriceOfProductModel += storeHouseReceipt.CarryPrice;
                                //}
                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت نگردد
                                //else
                                //{
                                //    ////هزینه حمل بستانکار میشود
                                //    if (storeHouseReceipt.CarryPrice != 0)
                                //    {
                                //        currentAccountingHeadId =
                                //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC") ?
                                //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId :
                                //        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                                //        clsDocumentDetails documentDetailsCarryPrice = new clsDocumentDetails
                                //        {
                                //            DocumentId = document.ID,
                                //            CreatorId = gCurrentId,
                                //            UserInfoId = null,
                                //            InsertDateTime = dateTimeNow
                                //        };
                                //        documentDetailsCarryPrice.AccountingHeadId = currentAccountingHeadId;
                                //        documentDetailsCarryPrice.Description =
                                //            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                //            "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                //            "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                //        documentDetailsCarryPrice.DebtorAmount = storeHouseReceipt.CarryPrice;
                                //        documentDetailsCarryPrice.CreditorAmount = 0;
                                //        documentDetailsCarryPrice.Order = OrderDebtor++;
                                //        _context.DocumentDetailses.Add(documentDetailsCarryPrice);
                                //    }
                                //}
                            }
                            ///وقتی هزینه حمل برعهده خریدار است
                            else
                            {
                                if (storeHouseReceipt.CarryPrice != 0)
                                {

                                    ////هزینه حمل بدهکار میشود
                                    currentAccountingHeadId =
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                                    clsDocumentDetails documentDetailsCarryPrice = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = storeHouseReceipt.UserInfoId,
                                        InsertDateTime = dateTimeNow,
                                        Review = 1
                                    };
                                    documentDetailsCarryPrice.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCarryPrice.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                    documentDetailsCarryPrice.DebtorAmount = storeHouseReceipt.CarryPrice;
                                    documentDetailsCarryPrice.CreditorAmount = 0;
                                    documentDetailsCarryPrice.Order = OrderDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsCarryPrice);

                                    ////هزینه حمل بستانکار میشود
                                    currentAccountingHeadId =
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC") ?
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                                    clsDocumentDetails documentDetails2 = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = storeHouseReceipt.UserInfoId,
                                        InsertDateTime = dateTimeNow,
                                        Review = 1
                                    };
                                    documentDetails2.AccountingHeadId = currentAccountingHeadId;
                                    documentDetails2.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                    documentDetails2.DebtorAmount = 0;
                                    documentDetails2.CreditorAmount = storeHouseReceipt.CarryPrice;
                                    documentDetails2.Order = OrderCreditor++;
                                    _context.DocumentDetailses.Add(documentDetails2);
                                }
                                //dAllPriceOfProductModel += storeHouseReceipt.CarryPrice;
                            }


                            /////
                            ///طرف بستانکار
                            ////جمع کل فاکتور بستانکار میشود
                            //long order1 = 1;

                            //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR1 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                            //            && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").ToList();

                            //currentAccountingHeadId =
                            //    lstAHSHR1.Count != 0 ?
                            //    lstAHSHR1.Single().AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;

                            currentAccountingHeadId =
                            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP") ?
                            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId :
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;
                            clsDocumentDetails documentDetails1 = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = storeHouseReceipt.UserInfoId,
                                InsertDateTime = dateTimeNow,
                                Review = 1
                            };
                            documentDetails1.AccountingHeadId = currentAccountingHeadId;
                            documentDetails1.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetails1.CreditorAmount = dAllPriceOfProductModel;
                            documentDetails1.DebtorAmount = 0;
                            documentDetails1.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetails1);

                            /////
                            ///طرف بدهکار
                            //////جمع کل فاکتور بدهکار میشود

                            //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                            //            && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").ToList();

                            //currentAccountingHeadId =
                            //    lstAHSHR.Count != 0 ?
                            //    lstAHSHR.Single().AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;

                            currentAccountingHeadId =
                            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText) ?
                            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).AccountingHeadId :
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).AccountingHeadId;
                            clsDocumentDetails documentDetailsAllPrice = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = storeHouseReceipt.UserInfoId,
                                InsertDateTime = dateTimeNow,
                                Review = 1
                            };
                            documentDetailsAllPrice.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsAllPrice.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetailsAllPrice.CreditorAmount = 0;
                            documentDetailsAllPrice.DebtorAmount = dAllPriceOfProductModel;
                            documentDetailsAllPrice.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetailsAllPrice);
                            ///طرف بستانکار
                            //////جمع کل فاکتور بستانکار میشود
                            //چک
                            if (PayingType == "cheque")
                            {
                                if (storeHouseReceipt.StorehouseReceiptChequePapers != null)
                                {
                                    //در صورتی که نوع پرداخت چک باشد، به تعداد چکها بستانکاری ثبت میگردد
                                    foreach (var cheque in storeHouseReceipt.StorehouseReceiptChequePapers)
                                    {

                                        //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR2 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                                        //        && x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).ToList();

                                        //currentAccountingHeadId =
                                        //    lstAHSHR2.Count != 0 ?
                                        //    lstAHSHR2.Single().AccountingHeadId :
                                        //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;


                                        currentAccountingHeadId =
                                            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText) ?
                                            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId :
                                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;
                                        clsDocumentDetails documentDetailsCheque = new clsDocumentDetails
                                        {
                                            DocumentId = document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow,
                                            Review = 1
                                        };
                                        documentDetailsCheque.AccountingHeadId = currentAccountingHeadId;
                                        documentDetailsCheque.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                            "<div><span>" + UserFullName + "</span></div>" +
                                            "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>" +
                                            "<div><span> چک به سریال " + cheque.ChequePaper.SerialNumber + " به مبلغ " + cheque.Value + " تاریخ صدور " + cheque.IssuanceDate + " و تاریخ سررسید " + cheque.DueDate
                                            + " </span></div>";
                                        documentDetailsCheque.CreditorAmount = cheque.Value;
                                        documentDetailsCheque.DebtorAmount = 0;
                                        documentDetailsCheque.Order = OrderCreditor++;
                                        _context.DocumentDetailses.Add(documentDetailsCheque);
                                    }
                                }
                            }
                            /////
                            ///حساب های نفد - کارت به کارت - کارت خوان
                            ///
                            else if (PayingType == "cash" || PayingType == "pos" || PayingType == "carttocart")
                            {
                                //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR2 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                                //    && x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).ToList();

                                //currentAccountingHeadId =
                                //    lstAHSHR2.Count != 0 ?
                                //    lstAHSHR2.Single().AccountingHeadId :
                                //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;

                                currentAccountingHeadId =
                                storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText) ?
                                storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId :
                                lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;
                                clsDocumentDetails documentDetailsOther = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = 1
                                };
                                documentDetailsOther.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsOther.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span>" + UserFullName + "</span></div>" +
                                    "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                                documentDetailsOther.CreditorAmount = dAllPriceOfProductModel;
                                documentDetailsOther.DebtorAmount = 0;
                                documentDetailsOther.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsOther);
                                break;
                            }
                            break;
                        }
                    ///ترکیبی
                    case "mixed":
                        {
                            //long order = 1000;
                            ///
                            ///طرف بدهکار
                            ///کل اقلام موجود در فاکتور بایستی بدهکار شوند
                            ////////////////////////foreach (var item in storeHouseReceipt.ProductModelStoreHouseReceipts)
                            ////////////////////////{
                            ////////////////////////    decimal CarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                            ////////////////////////    string ProductName = item.ProductModel.Product.Name;
                            ////////////////////////    string ProductModelName = item.ProductModel.Name;
                            ////////////////////////    string PAndPM_Name = ProductName + " - " + ProductModelName;
                            ////////////////////////    //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                            ////////////////////////    decimal dPriceOfEverProductModel = item.BuyPrice * item.AllCount;
                            ////////////////////////    decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                            ////////////////////////    if (item.Off != 0)
                            ////////////////////////    {
                            ////////////////////////        if (item.OffType.Name == "%")
                            ////////////////////////        {
                            ////////////////////////            dPriceOfEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                            ////////////////////////        }
                            ////////////////////////        else if (item.OffType.Name.ToLower() == "currency")
                            ////////////////////////        {
                            ////////////////////////            dPriceOfEverProductModel -= item.Off;
                            ////////////////////////        }
                            ////////////////////////    }
                            ////////////////////////    dPriceOfEverProductModelWithoutCarryPrice = dAllPriceOfProductModel;
                            ////////////////////////    if (checkDivideCarryPriceBetweenProducts)
                            ////////////////////////    {
                            ////////////////////////        dPriceOfEverProductModel += CarryPrice; //item.AllCount * dCarryPriceOffOnePM;
                            ////////////////////////    }

                            ////////////////////////    //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR3 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                            ////////////////////////    //        && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).ToList();

                            ////////////////////////    //currentAccountingHeadId =
                            ////////////////////////    //    lstAHSHR3.Count != 0 ?
                            ////////////////////////    //    lstAHSHR3.Single().AccountingHeadId :
                            ////////////////////////    //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId;


                            ////////////////////////    currentAccountingHeadId =
                            ////////////////////////        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()) ?
                            ////////////////////////        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId :
                            ////////////////////////        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId;
                            ////////////////////////    clsDocumentDetails documentDetailsMixed = new clsDocumentDetails
                            ////////////////////////    {
                            ////////////////////////        DocumentId = document.ID,
                            ////////////////////////        CreatorId = gCurrentId,
                            ////////////////////////        UserInfoId = storeHouseReceipt.UserInfoId,
                            ////////////////////////        InsertDateTime = dateTimeNow
                            ////////////////////////    };
                            ////////////////////////    documentDetailsMixed.AccountingHeadId = currentAccountingHeadId;
                            ////////////////////////    documentDetailsMixed.Description =
                            ////////////////////////        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            ////////////////////////        "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                            ////////////////////////        "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                            ////////////////////////    documentDetailsMixed.DebtorAmount = dPriceOfEverProductModel;
                            ////////////////////////    documentDetailsMixed.CreditorAmount = 0;
                            ////////////////////////    documentDetailsMixed.Order = order++;
                            ////////////////////////    _context.DocumentDetailses.Add(documentDetailsMixed);
                            ////////////////////////    dAllPriceOfProductModel += dPriceOfEverProductModel;
                            ////////////////////////    ///بدهکار
                            ////////////////////////    ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                            ////////////////////////    if (item.HasTaxAndToll)
                            ////////////////////////    {
                            ////////////////////////        decimal dTaxAndToll = 0;
                            ////////////////////////        string AnswerValueTypeName = item.TaxAndTollType.Name; //_context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CTATType".ToUpper()).AnswerValueType.Name;
                            ////////////////////////        decimal? dToll = item.TollValue; //_context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                            ////////////////////////        decimal? dTax = item.TaxValue; //_context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
                            ////////////////////////        if (AnswerValueTypeName == "%")
                            ////////////////////////        {
                            ////////////////////////            if (dToll != null)
                            ////////////////////////                dTaxAndToll += dPriceOfEverProductModelWithoutCarryPrice * (dToll.Value / 100);
                            ////////////////////////            if (dTax != null)
                            ////////////////////////                dTaxAndToll += dPriceOfEverProductModelWithoutCarryPrice * (dTax.Value / 100);
                            ////////////////////////        }
                            ////////////////////////        else if (AnswerValueTypeName.ToLower() == "currency")
                            ////////////////////////        {
                            ////////////////////////            if (dToll != null)
                            ////////////////////////                dTaxAndToll += dToll.Value;
                            ////////////////////////            if (dTax != null)
                            ////////////////////////                dTaxAndToll += dTax.Value;
                            ////////////////////////        }
                            ////////////////////////        currentAccountingHeadId =
                            ////////////////////////            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATD").AccountingHeadId;
                            ////////////////////////        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                            ////////////////////////        {
                            ////////////////////////            DocumentId = document.ID,
                            ////////////////////////            CreatorId = gCurrentId,
                            ////////////////////////            UserInfoId = storeHouseReceipt.UserInfoId,
                            ////////////////////////            InsertDateTime = dateTimeNow
                            ////////////////////////        };
                            ////////////////////////        documentDetails1.AccountingHeadId = currentAccountingHeadId;
                            ////////////////////////        documentDetails1.Description =
                            ////////////////////////        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            ////////////////////////        "<div><span> خرید از " + UserFullName + "</span></div>" +
                            ////////////////////////        "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                            ////////////////////////        documentDetails1.DebtorAmount = dTaxAndToll;
                            ////////////////////////        documentDetails1.CreditorAmount = 0;
                            ////////////////////////        documentDetails1.Order = order++;
                            ////////////////////////        _context.DocumentDetailses.Add(documentDetails1);
                            ////////////////////////        dAllPriceOfProductModel += dTaxAndToll;
                            ////////////////////////    }
                            ////////////////////////}
                            ////////////////////////////بدهکار
                            ////////////////////////////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                            ////////////////////////if (storeHouseReceipt.OffOnStoreHouseReceipt != 0)
                            ////////////////////////{
                            ////////////////////////    decimal dOffOnStoreHouseReceipt = 0;
                            ////////////////////////    string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                            ////////////////////////    if (offOnStoreHouseReceiptTypeName == "%")
                            ////////////////////////        dOffOnStoreHouseReceipt = dAllPriceOfProductModel * (storeHouseReceipt.OffOnStoreHouseReceipt / 100);
                            ////////////////////////    else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                            ////////////////////////        dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;

                            ////////////////////////    //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR1 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                            ////////////////////////    //            && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).ToList();

                            ////////////////////////    //currentAccountingHeadId =
                            ////////////////////////    //    lstAHSHR1.Count != 0 ?
                            ////////////////////////    //    lstAHSHR1.Single().AccountingHeadId :
                            ////////////////////////    //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId;


                            ////////////////////////    currentAccountingHeadId =
                            ////////////////////////            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()) ?
                            ////////////////////////            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId :
                            ////////////////////////            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId;
                            ////////////////////////    clsDocumentDetails documentDetails1 = new clsDocumentDetails
                            ////////////////////////    {
                            ////////////////////////        DocumentId = document.ID,
                            ////////////////////////        CreatorId = gCurrentId,
                            ////////////////////////        UserInfoId = storeHouseReceipt.UserInfoId,
                            ////////////////////////        InsertDateTime = dateTimeNow
                            ////////////////////////    };
                            ////////////////////////    documentDetails1.AccountingHeadId = currentAccountingHeadId;
                            ////////////////////////    documentDetails1.Description =
                            ////////////////////////    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            ////////////////////////    "<div><span>" + UserFullName + "</span></div>" +
                            ////////////////////////    "<div><span> بابت تخفیف روی حواله خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            ////////////////////////    documentDetails1.DebtorAmount = dOffOnStoreHouseReceipt;
                            ////////////////////////    documentDetails1.CreditorAmount = 0;
                            ////////////////////////    documentDetails1.Order = order++;
                            ////////////////////////    _context.DocumentDetailses.Add(documentDetails1);
                            ////////////////////////}
                            ////////////////////////if (storeHouseReceipt.IsCarryPriceByOur)
                            ////////////////////////{
                            ////////////////////////    string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                            ////////////////////////    ///بدهکار
                            ////////////////////////    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                            ////////////////////////    if (CarryPriceType.ToLower() == "be calculated separately")
                            ////////////////////////    {

                            ////////////////////////        //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR1 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                            ////////////////////////        //    && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").ToList();

                            ////////////////////////        //currentAccountingHeadId =
                            ////////////////////////        //    lstAHSHR1.Count != 0 ?
                            ////////////////////////        //    lstAHSHR1.Single().AccountingHeadId :
                            ////////////////////////        //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;


                            ////////////////////////        currentAccountingHeadId =
                            ////////////////////////            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                            ////////////////////////            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                            ////////////////////////            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                            ////////////////////////        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                            ////////////////////////        {
                            ////////////////////////            DocumentId = document.ID,
                            ////////////////////////            CreatorId = gCurrentId,
                            ////////////////////////            UserInfoId = storeHouseReceipt.UserInfoId,
                            ////////////////////////            InsertDateTime = dateTimeNow,
                            ////////////////////////        };
                            ////////////////////////        documentDetails1.AccountingHeadId = currentAccountingHeadId;
                            ////////////////////////        documentDetails1.Description =
                            ////////////////////////            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            ////////////////////////            "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                            ////////////////////////            "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                            ////////////////////////        documentDetails1.DebtorAmount = storeHouseReceipt.CarryPrice;
                            ////////////////////////        documentDetails1.CreditorAmount = 0;
                            ////////////////////////        documentDetails1.Order = order;
                            ////////////////////////        _context.DocumentDetailses.Add(documentDetails1);
                            ////////////////////////        dAllPriceOfProductModel += storeHouseReceipt.CarryPrice;
                            ////////////////////////    }
                            ////////////////////////}
                            ///
                            /// 
     /// 
     /// 
     /// 
     /// 

     decimal dAllTaxAndToll = 0;
                            foreach (var item in storeHouseReceipt.ProductModelStoreHouseReceipts)
                            {
                                decimal CarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                                string ProductName = item.ProductModel.Product.Name;
                                string ProductModelName = item.ProductModel.Name;
                                string PAndPM_Name = ProductName + " - " + ProductModelName;
                                //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                                decimal dPriceOfEverProductModel = item.BuyPrice * item.AllCount;
                                decimal dPriceOfEverProductModelWithCarryPrice = 0;
                                if (item.Off != 0)
                                {
                                    if (item.OffType.Name == "%")
                                    {
                                        dPriceOfEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                                    }
                                    else if (item.OffType.Name.ToLower() == "currency")
                                    {
                                        dPriceOfEverProductModel -= item.Off;
                                    }
                                }
                                //مجموع کل بایستی بدون مالیات و هزینه حمل جمع گردد
                                //فقط تخفیف بایستی کسر گردد
                                dAllPriceOfProductModel += dPriceOfEverProductModel;

                                dPriceOfEverProductModelWithCarryPrice = dPriceOfEverProductModel;
                                if (checkDivideCarryPriceBetweenProducts)
                                {
                                    dPriceOfEverProductModelWithCarryPrice += CarryPrice; //item.AllCount * dCarryPriceOffOnePM;
                                }
                                currentAccountingHeadId =
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD".ToUpper()) ?//"CAHSRDPMixedT".ToUpper()) ?
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD".ToUpper()).AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD".ToUpper()).AccountingHeadId;
                                clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = 1
                                };
                                documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                documentDetails1.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                                    "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                                //در صورتی هزینه حمل بر عهده خریدار باشد
                                if (storeHouseReceipt.IsCarryPriceByOur)
                                {
                                    string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                                    ///بدهکار
                                    ///در صورتی که سند حسابداری هزینه حمل، بین محصولات تقسیم شود
                                    if (CarryPriceType.ToLower() == "divide between products")
                                        documentDetails1.DebtorAmount = dPriceOfEverProductModelWithCarryPrice;
                                    else
                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetails1.DebtorAmount = dPriceOfEverProductModel;
                                }
                                //در صورتی که هزینه حمل بر عهده فروشنده باشد
                                else
                                    documentDetails1.DebtorAmount = dPriceOfEverProductModelWithCarryPrice;
                                documentDetails1.CreditorAmount = 0;
                                documentDetails1.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetails1);
                                ///بدهکار
                                ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                                if (item.HasTaxAndToll)
                                {
                                    decimal dTaxAndToll = 0;
                                    string AnswerValueTypeName = item.TaxAndTollType.Name; //_context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;
                                    decimal? dToll = item.TollValue; //_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                    decimal? dTax = item.TaxValue; //_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
                                    if (AnswerValueTypeName == "%")
                                    {
                                        if (dToll != null)
                                            dTaxAndToll += dPriceOfEverProductModel * (dToll.Value / 100);
                                        if (dTax != null)
                                            dTaxAndToll += dPriceOfEverProductModel * (dTax.Value / 100);
                                    }
                                    else if (AnswerValueTypeName.ToLower() == "currency")
                                    {
                                        if (dToll != null)
                                            dTaxAndToll += dToll.Value;
                                        if (dTax != null)
                                            dTaxAndToll += dTax.Value;
                                    }
                                    currentAccountingHeadId =
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATD").AccountingHeadId;
                                    clsDocumentDetails documentDetailsTaxAndToll2 = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow,
                                        Review = 1
                                    };
                                    documentDetailsTaxAndToll2.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsTaxAndToll2.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> خرید از " + UserFullName + "</span></div>" +
                                    "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                                    documentDetailsTaxAndToll2.DebtorAmount = dTaxAndToll;
                                    documentDetailsTaxAndToll2.CreditorAmount = 0;
                                    documentDetailsTaxAndToll2.Order = OrderDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsTaxAndToll2);
                                    dAllTaxAndToll += dTaxAndToll;
                                    dAllPriceOfProductModel += dTaxAndToll;
                                }
                            }

                            ///مجموع کل مالیات بستانکار میشود
                            //currentAccountingHeadId =
                            //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC") ?
                            //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC").AccountingHeadId :
                            //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC").AccountingHeadId;
                            //clsDocumentDetails documentDetails3 = new clsDocumentDetails
                            //{
                            //    DocumentId = document.ID,
                            //    CreatorId = gCurrentId,
                            //    UserInfoId = null,
                            //    InsertDateTime = dateTimeNow
                            //};
                            //documentDetails3.AccountingHeadId = currentAccountingHeadId;
                            //documentDetails3.Description =
                            //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            //    "<div><span>" + UserFullName + "</span></div>" +
                            //    "<div><span> جمع کل مالیات و ارزش افزوده " + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                            //documentDetails3.CreditorAmount = dAllTaxAndToll;
                            //documentDetails3.DebtorAmount = 0;
                            //documentDetails3.Order = order++;
                            //_context.DocumentDetailses.Add(documentDetails3);

                            ////میزان تخفیف برروی فاکتور از هزینه کل کسر میشود
                            if (storeHouseReceipt.OffOnStoreHouseReceipt != 0)
                            {
                                decimal dOffOnStoreHouseReceipt = 0;
                                string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                                if (offOnStoreHouseReceiptTypeName == "%")
                                {
                                    dOffOnStoreHouseReceipt = dAllPriceOfProductModel * (storeHouseReceipt.OffOnStoreHouseReceipt / 100);
                                    dOffOnStoreHouseReceipt = Math.Round(dOffOnStoreHouseReceipt);
                                }
                                else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                    dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;

                                dAllPriceOfProductModel -= dOffOnStoreHouseReceipt;

                                ///سند آن بایستی در بستانکاری ثبت گردد
                                currentAccountingHeadId =
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC") ?
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId;
                                clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = 1
                                };
                                documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                documentDetails1.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت تخفیف روی حواله خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                                documentDetails1.DebtorAmount = 0;
                                documentDetails1.CreditorAmount = dOffOnStoreHouseReceipt;
                                documentDetails1.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetails1);
                            }

                            ///وقتی هزینه حمل برعهده فروشنده است
                            if (!storeHouseReceipt.IsCarryPriceByOur)
                            {
                                //if (storeHouseReceipt.CarryPrice != 0)
                                //{

                                //    string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                                //    ///بدهکار
                                //    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                //    if (CarryPriceType.ToLower() == "be calculated separately")
                                //    {
                                //        ////هزینه حمل بدهکار میشود
                                //        currentAccountingHeadId =
                                //            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                                //            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                                //            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                                //        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                //        {
                                //            DocumentId = document.ID,
                                //            CreatorId = gCurrentId,
                                //            UserInfoId = null,
                                //            InsertDateTime = dateTimeNow
                                //        };
                                //        documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                //        documentDetails1.Description =
                                //            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                //            "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                //            "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                //        documentDetails1.DebtorAmount = storeHouseReceipt.CarryPrice;
                                //        documentDetails1.CreditorAmount = 0;
                                //        documentDetails1.Order = OrderDebtor++;
                                //        _context.DocumentDetailses.Add(documentDetails1);

                                //        ////هزینه حمل بستانکار میشود
                                //        currentAccountingHeadId =
                                //            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC") ?
                                //            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId :
                                //            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                                //        clsDocumentDetails documentDetails5 = new clsDocumentDetails
                                //        {
                                //            DocumentId = document.ID,
                                //            CreatorId = gCurrentId,
                                //            UserInfoId = null,
                                //            InsertDateTime = dateTimeNow
                                //        };
                                //        documentDetails5.AccountingHeadId = currentAccountingHeadId;
                                //        documentDetails5.Description =
                                //            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                //            "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                //            "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                //        documentDetails5.DebtorAmount = 0;
                                //        documentDetails5.CreditorAmount = storeHouseReceipt.CarryPrice;
                                //        documentDetails5.Order = OrderCreditor++;
                                //        _context.DocumentDetailses.Add(documentDetails5);
                                //    }
                                //    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت نگردد
                                //    else
                                //    {
                                //        ////هزینه حمل بستانکار میشود
                                //        if (storeHouseReceipt.CarryPrice != 0)
                                //        {
                                //            currentAccountingHeadId =
                                //            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC") ?
                                //            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId :
                                //            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                                //            clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                //            {
                                //                DocumentId = document.ID,
                                //                CreatorId = gCurrentId,
                                //                UserInfoId = null,
                                //                InsertDateTime = dateTimeNow
                                //            };
                                //            documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                //            documentDetails1.Description =
                                //                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                //                "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                //                "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                //            documentDetails1.DebtorAmount = storeHouseReceipt.CarryPrice;
                                //            documentDetails1.CreditorAmount = 0;
                                //            documentDetails1.Order = OrderDebtor++;
                                //            _context.DocumentDetailses.Add(documentDetails1);
                                //        }
                                //    }
                                //    //dAllPriceOfProductModel += storeHouseReceipt.CarryPrice;
                                //}
                                /////در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت نگردد
                                //else
                                //{
                                //    ////هزینه حمل بستانکار میشود
                                //    if (storeHouseReceipt.CarryPrice != 0)
                                //    {

                                //        currentAccountingHeadId =
                                //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC") ?
                                //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId :
                                //        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                                //        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                //        {
                                //            DocumentId = document.ID,
                                //            CreatorId = gCurrentId,
                                //            UserInfoId = null,
                                //            InsertDateTime = dateTimeNow
                                //        };
                                //        documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                //        documentDetails1.Description =
                                //            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                //            "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                //            "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                //        documentDetails1.DebtorAmount = storeHouseReceipt.CarryPrice;
                                //        documentDetails1.CreditorAmount = 0;
                                //        documentDetails1.Order = OrderDebtor++;
                                //        _context.DocumentDetailses.Add(documentDetails1);
                                //    }
                                //}
                            }
                            ///وقتی هزینه حمل برعهده خریدار است
                            else
                            {
                                if (storeHouseReceipt.CarryPrice != 0)
                                {
                                    ////هزینه حمل بدهکار میشود
                                    currentAccountingHeadId =
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                                    clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = storeHouseReceipt.UserInfoId,
                                        InsertDateTime = dateTimeNow,
                                        Review = 1
                                    };
                                    documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                    documentDetails1.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                    documentDetails1.DebtorAmount = storeHouseReceipt.CarryPrice;
                                    documentDetails1.CreditorAmount = 0;
                                    documentDetails1.Order = OrderDebtor++;
                                    _context.DocumentDetailses.Add(documentDetails1);
                                    ////هزینه حمل بستانکار میشود
                                    currentAccountingHeadId =
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC") ?
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                                    clsDocumentDetails documentDetails4 = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = storeHouseReceipt.UserInfoId,
                                        InsertDateTime = dateTimeNow,
                                        Review = 1
                                    };
                                    documentDetails4.AccountingHeadId = currentAccountingHeadId;
                                    documentDetails4.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                    documentDetails4.DebtorAmount = 0;
                                    documentDetails4.CreditorAmount = storeHouseReceipt.CarryPrice;
                                    documentDetails4.Order = OrderCreditor++;
                                    _context.DocumentDetailses.Add(documentDetails4);
                                }
                                //dAllPriceOfProductModel += storeHouseReceipt.CarryPrice;
                            }



                            /////
                            ///طرف بستانکار
                            //////جمع کل فاکتور بستانکار میشود
                            ///
                            //long order1 = 1;

                            //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                            //        && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").ToList();

                            //currentAccountingHeadId =
                            //    lstAHSHR.Count != 0 ?
                            //    lstAHSHR.Single().AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;


                            currentAccountingHeadId =
                            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP") ?
                            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId :
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;
                            clsDocumentDetails documentDetails = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = storeHouseReceipt.UserInfoId,
                                InsertDateTime = dateTimeNow,
                                Review = 1
                            };
                            documentDetails.AccountingHeadId = currentAccountingHeadId;
                            documentDetails.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetails.CreditorAmount = dAllPriceOfProductModel;
                            documentDetails.DebtorAmount = 0;
                            documentDetails.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetails);

                            /////
                            ///طرف بستانکار
                            //////جمع کل فاکتور بستانکار میشود
                            ///چون ترکیبی میباشد در چندین رکورد درج میگردد
                            decimal dPriceCreditor = 0;
                            List<clsStoreHouseReceiptPayingTypeMixed> lstStoreHouseReceiptPayingTypeMixed =
                                _context.StoreHouseReceiptPayingTypeMixeds.Where(x => x.StoreHouseReceiptId == storeHouseReceipt.ID).ToList();
                            if (lstStoreHouseReceiptPayingTypeMixed.Count != 0)
                            //if (storeHouseReceipt.StoreHouseReceiptPayingTypeMixeds != null)
                            {
                                //List<clsStoreHouseReceiptPayingTypeMixed> lstStoreHouseReceiptPayingTypeMixed = storeHouseReceipt.StoreHouseReceiptPayingTypeMixeds.ToList();
                                string strQuestionAbb = "";
                                foreach (var PayingTypeMixed in lstStoreHouseReceiptPayingTypeMixed)
                                {
                                    string strPayingTypeName = PayingTypeMixed.PayingType.Name.ToLower();
                                    switch (strPayingTypeName)
                                    {
                                        case "creditor":
                                            strQuestionAbb = "CAHSRCNP";
                                            break;
                                        case "cash":
                                            strQuestionAbb = "CAHSRCPCASHT";
                                            break;
                                        case "pos":
                                            strQuestionAbb = "CAHSRCPPOST";
                                            break;
                                        case "carttocart":
                                            strQuestionAbb = "CAHSRCPSENDCT";
                                            break;
                                        case "cheque":
                                            strQuestionAbb = "CAHSRCPCHEQUET";
                                            break;
                                    }

                                    currentAccountingHeadId = PayingTypeMixed.AccountingHeadStoreHouseReceiptPayingTypeMixeds != null ? PayingTypeMixed.AccountingHeadStoreHouseReceiptPayingTypeMixeds.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb) ?
                                        PayingTypeMixed.AccountingHeadStoreHouseReceiptPayingTypeMixeds.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId
                                        : lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId;

                                    if (strPayingTypeName == "creditor")
                                    {
                                        //Guid currentAccountingHeadId1 =
                                        //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                                        //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                                        //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;

                                        dPriceCreditor = PayingTypeMixed.ValuePrice;
                                        ////بایستی یک سند بدهکاری برایش ثبت گردد
                                        //clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                        //{
                                        //    DocumentId = document.ID,
                                        //    CreatorId = gCurrentId,
                                        //    UserInfoId = null,
                                        //    InsertDateTime = dateTimeNow
                                        //};
                                        //documentDetails1.AccountingHeadId = currentAccountingHeadId1;
                                        //documentDetails1.Description =
                                        //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        //    "<div><span>" + UserFullName + "</span></div>" +
                                        //    "<div><span> مبلغ " + PayingTypeMixed.ValuePrice + "</span></div>" +
                                        //    "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                                        //documentDetails1.CreditorAmount = 0;
                                        //documentDetails1.DebtorAmount = PayingTypeMixed.ValuePrice;
                                        //documentDetails1.Order = order1++;
                                        //_context.DocumentDetailses.Add(documentDetails1);

                                        ////بایستی یک سند بستانکاری برایش ثبت گردد
                                        //documentDetails1 = new clsDocumentDetails
                                        //{
                                        //    DocumentId = document.ID,
                                        //    CreatorId = gCurrentId,
                                        //    UserInfoId = storeHouseReceipt.UserInfoId,
                                        //    InsertDateTime = dateTimeNow
                                        //};
                                        //documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                        //documentDetails1.Description =
                                        //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        //    "<div><span>" + UserFullName + "</span></div>" +
                                        //    "<div><span> مبلغ " + PayingTypeMixed.ValuePrice + "</span></div>" +
                                        //    "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                                        //documentDetails1.CreditorAmount = PayingTypeMixed.ValuePrice;
                                        //documentDetails1.DebtorAmount = 0;
                                        //documentDetails1.Order = order1++;
                                        //_context.DocumentDetailses.Add(documentDetails1);
                                    }
                                    if (strPayingTypeName == "cash" || strPayingTypeName == "pos" || strPayingTypeName == "carttocart")
                                    {
                                        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                        {
                                            DocumentId = document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow,
                                            Review = 1
                                        };
                                        documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                        documentDetails1.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                            "<div><span>" + UserFullName + "</span></div>" +
                                            "<div><span> مبلغ " + PayingTypeMixed.ValuePrice + "</span></div>" +
                                            "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                                        documentDetails1.CreditorAmount = PayingTypeMixed.ValuePrice;
                                        documentDetails1.DebtorAmount = 0;
                                        documentDetails1.Order = OrderCreditor++;
                                        _context.DocumentDetailses.Add(documentDetails1);
                                    }
                                    //در صورتی که نوع پرداخت چک باشد، به تعداد چکها بدهکاری ثبت میگردد
                                    else if (strPayingTypeName == "cheque")
                                    {
                                        if (PayingTypeMixed.StoreHouseReceiptPayingTypeMixedChequePapers != null)
                                        {
                                            foreach (var PayingTypeMixedChequePapers in PayingTypeMixed.StoreHouseReceiptPayingTypeMixedChequePapers)
                                            {
                                                clsDocumentDetails documentDetailsCheque1 = new clsDocumentDetails
                                                {
                                                    DocumentId = document.ID,
                                                    CreatorId = gCurrentId,
                                                    UserInfoId = null,
                                                    InsertDateTime = dateTimeNow,
                                                    Review = 1
                                                };
                                                documentDetailsCheque1.AccountingHeadId = currentAccountingHeadId;
                                                documentDetailsCheque1.Description =
                                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                                    "<div><span>" + UserFullName + "</span></div>" +
                                                    "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>" +
                                                    "<div><span> چک به سریال " + PayingTypeMixedChequePapers.ChequePaper.SerialNumber + " به مبلغ " + PayingTypeMixedChequePapers.Value + " تاریخ صدور " + PayingTypeMixedChequePapers.IssuanceDate.Date + " و تاریخ سررسید " + PayingTypeMixedChequePapers.DueDate.Date
                                                    + " </span></div>";
                                                documentDetailsCheque1.CreditorAmount = PayingTypeMixedChequePapers.Value;
                                                documentDetailsCheque1.DebtorAmount = 0;
                                                documentDetailsCheque1.Order = OrderCreditor++;
                                                _context.DocumentDetailses.Add(documentDetailsCheque1);
                                            }
                                        }
                                    }
                                }
                            }

                            /////
                            ///طرف بدهکار
                            //////جمع کل فاکتور بدهکار میشود
                            //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR2 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                            //        && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").ToList();

                            //currentAccountingHeadId =
                            //    lstAHSHR2.Count != 0 ?
                            //    lstAHSHR2.Single().AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;

                            currentAccountingHeadId =
                            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()) ?
                            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId :
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId;
                            clsDocumentDetails documentDetails2 = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = storeHouseReceipt.UserInfoId,
                                InsertDateTime = dateTimeNow,
                                Review = 1
                            };
                            documentDetails2.AccountingHeadId = currentAccountingHeadId;
                            documentDetails2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetails2.CreditorAmount = 0;
                            documentDetails2.DebtorAmount = dAllPriceOfProductModel - dPriceCreditor;
                            documentDetails2.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetails2);
                            break;
                        }
                    default:
                        break;
                }
            };
           */
        }
}