using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Commands.InsertAutoDoc;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.DocumentSection.AutoDocumenting.Forms;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Commands.InsertAutoDoc;

public class InsertAutoDocService : IInsertAutoDocService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    public InsertAutoDocService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }

    private decimal? GetFinalPriceFinal(Guid sellFactorId)
    {
        clsSellFactor sellFactor = _context.SellFactors.Include(x => x.ProductModelSellFactors).ThenInclude(x => x.OffType).Where(x => x.ID == sellFactorId).FirstOrDefault();
        decimal? AllFinalPrice = 0;
        decimal? AllFinalPriceWithoutOff = 0;
        foreach (var item in sellFactor.ProductModelSellFactors)
        {
            decimal? dFinalPrice = GetFinalPrice(new RequestForInsertAutoDocDto
            {
                SellPrice = item.SellPrice,
                HasTaxAndToll = item.HasTaxAndToll,
                Off = item.Off,
                OffTypeName = item.OffType.Name,
                Count = item.Count,
            });

            AllFinalPriceWithoutOff += dFinalPrice;
        }
        AllFinalPrice = AllFinalPriceWithoutOff;
        decimal offOnSellFactor = sellFactor.OffOnSellFactor;
        string offOnSellFactorTypeName = sellFactor.OffOnSellFactorType.Name;
        if (offOnSellFactorTypeName == "%")
        {
            AllFinalPrice -= (AllFinalPrice * offOnSellFactor) / 100;
        }
        else if (offOnSellFactorTypeName.ToLower() == "currency")
        {
            AllFinalPrice -= offOnSellFactor;
        }
        return AllFinalPrice;
    }

    private decimal? GetFinalPrice(RequestForInsertAutoDocDto Request)
    {
        decimal? AllPrice = 0;
        var QuestionSetting = _context.QuestionSettings.Where(x => x.Abbreviation.ToLower() == "etax" ||
                                                                   x.Abbreviation.ToLower() == "etoll").Select(QS => new QuestionSettingDto
                                                                   {
                                                                       Question = QS.Question,
                                                                       Value = QS.Settings.FirstOrDefault().AnswerValue
                                                                   }).ToList();

        string AnswerTypeName = _context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer)
            .SingleOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;
        decimal? BasePrice = Request.Count * Request.SellPrice;
        AllPrice = BasePrice;
        if (Request.Off != 0)
        {
            if (Request.OffTypeName == "%")
            {
                AllPrice -= (BasePrice * Request.Off) / 100;
            }
            else if (Request.OffTypeName.ToLower() == "currency")
            {
                AllPrice -= Request.Off;
            }
        }
        if (Request.HasTaxAndToll == true)
        {
            decimal? QSValues = 0;
            foreach (var QS in QuestionSetting)
            {
                QSValues += QS.Value;
            }
            if (AnswerTypeName == "%")
                AllPrice += AllPrice * (QSValues / 100);
            else if (AnswerTypeName.ToLower() == "currency")
                AllPrice += QSValues;
        }
        return AllPrice;
    }

    public ResultDto InsertAutoDoc(InsertAutoDocFrm Request)
    {
        DateTime _now = _dateTimeService.GetDateTimeNow();
        Guid currentUserId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        Guid DocTypeId = _context.BaseInfos.Include(x => x.BaseInfoType)
            .Single(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "normal").ID;
        clsUserInfo User = _context.Users.Where(x => x.Id == Request.UserId).FirstOrDefault();
        long Number = 0;
        clsDocument document = new clsDocument();
        Guid DocumentId = new Guid();
        if (Request.Number != null)
        {
            document = _context.Documents.Where(x => x.Number == Request.Number).FirstOrDefault();
            if (document != null)
            {
                DocumentId = document.ID;
                Number = Request.Number.Value;
            }
            else
            {
                clsSetting Setting = _context.Settings.Include(x => x.QuestionSetting).Where(x => x.QuestionSetting.Abbreviation.ToLower() == "autodocdnum").FirstOrDefault();
                bool blnAnswer = Setting == null ? false : Setting.AnswerBool == null ? false : Setting.AnswerBool.Value;
                if (blnAnswer)
                {
                    DocumentId = Guid.NewGuid();
                    document = new clsDocument
                    {
                        ID = DocumentId,
                        Date = _now,
                        Comment = Request.Description,
                        Number = Number,
                        CreatorId = currentUserId,
                        InsertDateTime = _now,
                        IsTemp = false,
                        Type = DocTypeId,
                    };
                    _context.Documents.Add(document);
                }
                else
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "number document can not be found",
                    };
                }
            }
        }
        else
        {
            var DocumentsLastNumber = _context.Documents.OrderByDescending(x => x.Number).FirstOrDefault();
            if (DocumentsLastNumber != null)
            {
                Number = DocumentsLastNumber.Number;
                if (Request.Number == null)
                {
                    Number++;
                }
            }
            else
                Number = 1;
            ///////////
            DocumentId = Guid.NewGuid();
            document = new clsDocument
            {
                ID = DocumentId,
                Date = _now,
                Comment = Request.Description,
                Number = Number,
                CreatorId = currentUserId,
                InsertDateTime = _now,
                IsTemp = false,
                Type = DocTypeId,
            };
            _context.Documents.Add(document);
        }

        var AutoDocumentingType = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "autodocumentingtype")
            .Select(x => new
            {
                x.Name,
                x.ID,
            }).ToList();


        Guid? UserId = null;
        int Order = 1;
        if (Request.Value != 0)
        {
            string TypeName = AutoDocumentingType.Single(x => x.ID == Request.TypeId).Name.ToLower();
            switch (TypeName)
            {
                case "cashboxtobank"://صندوق به بانک
                    {
                        //Guid DocumentId = Guid.NewGuid();
                        //clsDocument document = new clsDocument
                        //{
                        //    ID = DocumentId,
                        //    Date = _now,
                        //    Comment = Request.Description,
                        //    Number = Number,
                        //    CreatorId = currentUserId,
                        //    InsertDateTime = _now,
                        //    IsTemp = false,
                        //    Type = DocTypeId,
                        //};
                        //_context.Documents.Add(document);

                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = DocumentId,
                            InsertDateTime = _now,
                            Description = Request.Description,
                            CreatorId = currentUserId,
                            DebtorAmount = 0,
                            Order = Order++,
                            CreditorAmount = Request.Value,
                            AccountingHeadId = Request.CashBoxId != null ? Request.CashBoxId.Value : new Guid(),
                        };
                        _context.DocumentDetailses.Add(documentDetails);

                        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                        {
                            DocumentId = DocumentId,
                            InsertDateTime = _now,
                            Description = Request.Description,
                            CreatorId = currentUserId,
                            DebtorAmount = Request.Value,
                            Order = Order++,
                            CreditorAmount = 0,
                            AccountingHeadId = Request.BankId != null ? Request.BankId.Value : new Guid(),
                        };
                        _context.DocumentDetailses.Add(documentDetails1);
                        break;
                    }
                case "receivefromaccount"://دریافت از طرف حساب
                    {
                        Guid From =
                            //Request.CashBoxOrBankOrCheque == null ? _context.AccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToLower() == "doctaken").AccountingHeadId:
                            Request.CashBoxOrBankOrCheque == true ? Request.CashBoxId != null ? Request.CashBoxId.Value : new Guid() :
                                Request.BankId != null ? Request.BankId.Value : new Guid();
                        Guid AhTradeCreditorId = _context.AccountingHeadDefaultForRecieptses.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToLower() == "tradecreditors").AccountingHeadId;
                        Guid OffPriceId = _context.AccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToLower() == "offpriced").AccountingHeadId;
                        decimal dValue = 0;

                        if (Request.Off != null)
                            dValue = Request.Value - Request.Off.Value;
                        else
                            dValue = Request.Value;

                        sellFactorForAutoInsertDocDto sellFactor = new sellFactorForAutoInsertDocDto();
                        if (Request.FactorCode != null)
                        {
                            sellFactor = _context.SellFactors.Include(x => x.SellFactorPaied)
                                .Include(x => x.ProductModelSellFactors).ThenInclude(x => x.OffType)
                                .Where(x => x.Code == Request.FactorCode).Select(item => new sellFactorForAutoInsertDocDto
                                {
                                    ID = item.ID,
                                    AllPrice = item.AllPrice,
                                    AllPricePaied = item.SellFactorPaied.Sum(x => x.Value),
                                    BuyerId = item.BuyerId
                                }).FirstOrDefault();

                            UserId = sellFactor.BuyerId;
                        }
                        else
                        {
                            UserId = Request.UserId;
                        }

                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = DocumentId,
                            InsertDateTime = _now,
                            Description = Request.Description,
                            CreatorId = currentUserId,
                            DebtorAmount = 0,
                            CreditorAmount = dValue,
                            Order = Order++,
                            AccountingHeadId = AhTradeCreditorId,
                            UserInfoId = UserId
                        };
                        _context.DocumentDetailses.Add(documentDetails);

                        //یعنی به صندوق یا به بانک مبلغ انتقال یافته
                        if (Request.CashBoxOrBankOrCheque != null)
                        {
                            clsDocumentDetails documentDetails1 = new clsDocumentDetails
                            {
                                DocumentId = DocumentId,
                                InsertDateTime = _now,
                                Description = Request.Description,
                                CreatorId = currentUserId,
                                DebtorAmount = dValue,
                                CreditorAmount = 0,
                                Order = Order++,
                                AccountingHeadId = From,
                            };
                            _context.DocumentDetailses.Add(documentDetails1);
                        }
                        ////اگر چک یک عدد باشد میتواند با کد بالا یکی شود
                        ////اگر چند برگه چک باشد بایستی به ازای کلیه برگه ها سند ثبت شود
                        ////یعنی چک ارسال شده است
                        //if (Request.CashBoxOrBankOrCheque == null)
                        //{
                        //    clsDocumentDetails documentDetailsCheque = new clsDocumentDetails
                        //    {
                        //        DocumentId = DocumentId,
                        //        InsertDateTime = _now,
                        //        Description = Request.Description,
                        //        CreatorId = currentUserId,
                        //        DebtorAmount = dValue,
                        //        CreditorAmount = 0,
                        //        Order = Order++,
                        //        AccountingHeadId = From,
                        //    };
                        //    _context.DocumentDetailses.Add(documentDetailsCheque);
                        //}

                        if (Request.Off != null)
                        {
                            clsDocumentDetails documentDetailsOff = new clsDocumentDetails
                            {
                                DocumentId = DocumentId,
                                InsertDateTime = _now,
                                Description = Request.Description,
                                CreatorId = currentUserId,
                                DebtorAmount = Request.Off.Value,
                                CreditorAmount = 0,
                                Order = Order++,
                                AccountingHeadId = OffPriceId,
                            };
                            _context.DocumentDetailses.Add(documentDetailsOff);
                        }




                        ///در این حالت بایستی یا کاربر ارسال گردد یا فاکتور ارسال گردد
                        // فاکتور ارسال میشود
                        if (Request.FactorCode != null)
                        {
                            //sellFactorForAutoInsertDocDto sellFactor = _context.SellFactors.Include(x => x.SellFactorPaied)
                            //    .Include(x => x.ProductModelStockSellFactors).ThenInclude(x => x.OffType)
                            //    .Where(x => x.Code == Request.FactorCode).Select(item => new sellFactorForAutoInsertDocDto
                            //    {
                            //        ID = item.ID,
                            //        AllPrice = item.AllPrice,
                            //        AllPricePaied = item.SellFactorPaied.Sum(x => x.Value),
                            //        BuyerId = item.BuyerId
                            //    }).FirstOrDefault();

                            //UserId = sellFactor.BuyerId;

                            decimal? AllFinalPrice = sellFactor.AllPrice - sellFactor.AllPricePaied; //GetFinalPriceFinal(sellFactor);
                            List<sellFactorForAutoInsertDocDto> lstSellFactor = new List<sellFactorForAutoInsertDocDto>();
                            decimal? dRemain = 0;
                            //در هر صورت فاکتور اول در لیست پرداخت ها قرار میگیرد
                            lstSellFactor.Add(sellFactor);
                            if (AllFinalPrice <= dValue)
                            {
                                //اگر مبلغ بیش از مقدار فاکتور اول باشد، مابقی فاکتورها نیز در لیست پرداخت قرار میگیرند
                                List<sellFactorForAutoInsertDocDto> lstAllUserSellFactor =
                                _context.SellFactors.Include(x => x.SellFactorPaied).Where(x => x.BuyerId == Request.UserId && x.Confirm == true && x.PayingStatus == false)
                                .Select(item => new sellFactorForAutoInsertDocDto
                                {
                                    ID = item.ID,
                                    AllPrice = item.AllPrice,
                                    AllPricePaied = item.SellFactorPaied.Sum(x => x.Value)
                                }).ToList();
                                //dRemain = dValue - AllFinalPrice;
                                foreach (var item in lstAllUserSellFactor)
                                {
                                    if (item != sellFactor)
                                    {
                                        if (item.AllPrice == null)
                                        {
                                            AllFinalPrice = item.AllPrice;// GetFinalPriceFinal(item.ID);
                                            item.AllPrice = AllFinalPrice;
                                        }
                                        else
                                            AllFinalPrice = item.AllPrice;
                                        AllFinalPrice += (AllFinalPrice - item.AllPricePaied);
                                        dRemain = dValue - AllFinalPrice;
                                        lstSellFactor.Add(item);
                                        if (dRemain <= 0)
                                            break;
                                    }
                                }
                            }

                            foreach (var item in lstSellFactor)
                            {
                                decimal dPrice = (item.AllPrice != null ? item.AllPrice.Value : 0) - (item.AllPricePaied != null ? item.AllPricePaied.Value : 0);
                                decimal dRemain1 = dValue - dPrice;
                                decimal dPaymentValue = 0;
                                if (dRemain1 >= 0)
                                    dPaymentValue = dPrice;
                                else
                                    dPaymentValue = dRemain1;

                                clsSellFactorPaied sellFactorPaied = new clsSellFactorPaied
                                {
                                    CreatorId = currentUserId,
                                    InsertDateTime = _now,
                                    SellFactorId = item.ID,
                                    Value = dPaymentValue,
                                    DocumentDetailsId = documentDetails.ID
                                };
                                _context.SellFactorPaieds.Add(sellFactorPaied);
                            }


                            //if (lstSellFactor.Count > 0)
                            //{
                            //    //////////////
                            //    //در صورتی که مبلغ ارسالی بیشتر از کل مبلغ یاشد، مابقی مبلغ برای تسویه سایر فاکتورها کاربر استفاده میشود
                            //    decimal dRemainPrice = dValue;
                            //    while (true)
                            //    {
                            //        clsSellFactorPaied sellFactorPaied = new clsSellFactorPaied
                            //        {
                            //            CreatorId = currentUserId,
                            //            InsertDateTime = _now,
                            //            SellFactorId = sellFactor.ID,
                            //            Value = dValue,
                            //        };
                            //        _context.SellFactorPaieds.Add(sellFactorPaied);
                            //        if (dRemainPrice <= AllFinalPrice)
                            //        {
                            //            clsSellFactorPaied sellFactorPaied = new clsSellFactorPaied
                            //            {
                            //                CreatorId = currentUserId,
                            //                InsertDateTime = _now,
                            //                SellFactorId = sellFactor.ID,
                            //                Value = dRemainPrice,
                            //            };
                            //            _context.SellFactorPaieds.Add(sellFactorPaied);
                            //        }
                            //        else
                            //        {
                            //            dRemainPrice = AllFinalPrice - dRemainPrice;
                            //        }
                            //        break;
                            //    }
                            //}

                            //if (dValue > AllFinalPrice)
                            //{
                            //    return new ResultDto()
                            //    {
                            //        IsSuccess = false,
                            //        Message = "value greater than factor price",
                            //    };
                            //}
                            //else if()
                            //{

                            //}
                        }
                        // کاربر انتخاب شده است
                        else
                        {
                            UserId = Request.UserId;

                            List<sellFactorForAutoInsertDocDto> lstAllUserSellFactor =
                                _context.SellFactors.Include(x => x.SellFactorPaied).Where(x => x.BuyerId == Request.UserId && x.Confirm == true && x.PayingStatus == false)
                                .Select(item => new sellFactorForAutoInsertDocDto
                                {
                                    ID = item.ID,
                                    AllPrice = item.AllPrice,
                                    AllPricePaied = item.SellFactorPaied.Sum(x => x.Value)
                                }).ToList();
                            //dRemain = dValue - AllFinalPrice;
                            decimal? AllFinalPrice = 0;
                            decimal? dRemain = 0;
                            List<sellFactorForAutoInsertDocDto> lstSellFactor = new List<sellFactorForAutoInsertDocDto>();
                            foreach (var item in lstAllUserSellFactor)
                            {
                                if (item.AllPrice == null)
                                {
                                    AllFinalPrice = item.AllPrice; //GetFinalPriceFinal(item.ID);
                                    item.AllPrice = AllFinalPrice;
                                }
                                AllFinalPrice += (item.AllPrice - item.AllPricePaied);
                                dRemain = dValue - AllFinalPrice;
                                lstSellFactor.Add(item);
                                if (dRemain <= 0)
                                    break;
                            }

                            foreach (var item in lstSellFactor)
                            {

                                decimal dPrice = (item.AllPrice != null ? item.AllPrice.Value : 0) - (item.AllPricePaied != null ? item.AllPricePaied.Value : 0);
                                decimal dRemain1 = dValue - dPrice;
                                decimal dPaymentValue = 0;
                                if (dRemain1 >= 0)
                                    dPaymentValue = dPrice;
                                else
                                    dPaymentValue = dRemain1;

                                clsSellFactorPaied sellFactorPaied = new clsSellFactorPaied
                                {
                                    CreatorId = currentUserId,
                                    InsertDateTime = _now,
                                    SellFactorId = item.ID,
                                    Value = dPaymentValue,
                                    DocumentDetailsId = documentDetails.ID
                                };
                                _context.SellFactorPaieds.Add(sellFactorPaied);
                            }
                        }

                        break;
                    }

                case "receivefrombank"://دریافت از بانک
                    {
                        //Guid DocumentId = Guid.NewGuid();
                        //clsDocument document = new clsDocument
                        //{
                        //    ID = DocumentId,
                        //    Date = _now,
                        //    Comment = Request.Description,
                        //    Number = Number,
                        //    CreatorId = currentUserId,
                        //    InsertDateTime = _now,
                        //    IsTemp = false,
                        //    Type = DocTypeId,
                        //};
                        //_context.Documents.Add(document);
                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = DocumentId,
                            InsertDateTime = _now,
                            Description = Request.Description,
                            CreatorId = currentUserId,
                            DebtorAmount = 0,
                            CreditorAmount = Request.Value,
                            Order = Order++,
                            AccountingHeadId = Request.BankId != null ? Request.BankId.Value : new Guid(),
                        };
                        _context.DocumentDetailses.Add(documentDetails);

                        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                        {
                            DocumentId = DocumentId,
                            InsertDateTime = _now,
                            Description = Request.Description,
                            CreatorId = currentUserId,
                            DebtorAmount = Request.Value,
                            CreditorAmount = 0,
                            Order = Order++,
                            AccountingHeadId = Request.AccountId1 != null ? Request.AccountId1.Value : new Guid(),
                        };
                        _context.DocumentDetailses.Add(documentDetails1);
                        break;
                    }

                case "paymenttoaccount"://پرداخت به طرف حساب
                    {
                        Guid From = //Request.CashBoxOrBankOrCheque == null ? _context.AccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToLower() == "docpayable").AccountingHeadId : 
                            Request.CashBoxOrBankOrCheque == true ? Request.CashBoxId != null ? Request.CashBoxId.Value : new Guid() :
                                Request.BankId != null ? Request.BankId.Value : new Guid();
                        Guid AhTradeDebtorId = _context.AccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToLower() == "tradedebtors").AccountingHeadId;
                        Guid OffPriceId = _context.AccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToLower() == "offpricec").AccountingHeadId;
                        //Guid? UserId = null;
                        decimal dValue = 0;
                        if (Request.Off != null)
                            dValue = Request.Value - Request.Off.Value;
                        else
                            dValue = Request.Value;
                        ///در این حالت بایستی یا کاربر ارسال گردد یا فاکتور ارسال گردد
                        //یا فاکتور ارسال میشود
                        //if (Request.FactorCode != null)
                        //{
                        //    clsSellFactor sellFactor = _context.SellFactors.Include(x => x.ProductModelStockSellFactors).ThenInclude(x => x.OffType)
                        //        .Where(x => x.Code == Request.FactorCode).FirstOrDefault();
                        //    decimal? AllFinalPrice = 0;
                        //    decimal? AllFinalPriceWithoutOff = 0;
                        //    foreach (var item in sellFactor.ProductModelStockSellFactors)
                        //    {
                        //        decimal? dFinalPrice = GetFinalPrice(new RequestForGetAllPriceInsertedInSellFactorDto
                        //        {
                        //            SellPrice = item.SellPrice,
                        //            HasTaxAndToll = item.HasTaxAndToll,
                        //            Off = item.Off,
                        //            OffTypeName = item.OffType.Name,
                        //            Count = item.Count,
                        //        });

                        //        AllFinalPriceWithoutOff += dFinalPrice;
                        //    }
                        //    AllFinalPrice = AllFinalPriceWithoutOff;
                        //    decimal offOnSellFactor = sellFactor.OffOnSellFactor;
                        //    string offOnSellFactorTypeName = sellFactor.OffOnSellFactorType.Name;
                        //    if (offOnSellFactorTypeName == "%")
                        //    {
                        //        AllFinalPrice -= (AllFinalPrice * offOnSellFactor) / 100;
                        //    }
                        //    else if (offOnSellFactorTypeName.ToLower() == "currency")
                        //    {
                        //        AllFinalPrice -= offOnSellFactor;
                        //    }
                        //    //////////////
                        //    //////////////
                        //    //////////////
                        //    //////////////
                        //    //وقتی فاکتور انتخاب میشود، بایستی پرداختی انتخاب شده بیشتر از مبلغ نهایی فاکتور نباشد
                        //    if (dValue > AllFinalPrice)
                        //    {
                        //        return new ResultDto()
                        //        {
                        //            IsSuccess = false,
                        //            Message = "value greater than factor price",
                        //        };
                        //    }
                        //    if (sellFactor != null)
                        //    {
                        //        UserId = sellFactor.BuyerId;
                        //    }
                        //}
                        //یا کاربر انتخاب شده است
                        //else
                        //{
                        UserId = Request.UserId;
                        //}

                        //Guid DocumentId = Guid.NewGuid();
                        //clsDocument document = new clsDocument
                        //{
                        //    ID = DocumentId,
                        //    Date = _now,
                        //    Comment = Request.Description,
                        //    Number = Number,
                        //    CreatorId = currentUserId,
                        //    InsertDateTime = _now,
                        //    IsTemp = false,
                        //    Type = DocTypeId,
                        //};
                        //_context.Documents.Add(document);
                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = DocumentId,
                            InsertDateTime = _now,
                            Description = Request.Description,
                            CreatorId = currentUserId,
                            DebtorAmount = dValue,
                            CreditorAmount = 0,
                            Order = Order++,
                            AccountingHeadId = AhTradeDebtorId,
                            UserInfoId = UserId
                        };
                        _context.DocumentDetailses.Add(documentDetails);

                        //یعنی به صندوق یا به بانک مبلغ انتقال یافته
                        if (Request.CashBoxOrBankOrCheque != null)
                        {
                            clsDocumentDetails documentDetails1 = new clsDocumentDetails
                            {
                                DocumentId = DocumentId,
                                InsertDateTime = _now,
                                Description = Request.Description,
                                CreatorId = currentUserId,
                                DebtorAmount = 0,
                                Order = Order++,
                                CreditorAmount = dValue,
                                AccountingHeadId = From,
                            };
                            _context.DocumentDetailses.Add(documentDetails1);
                        }
                        ////اگر چک یک عدد باشد میتواند با کد بالا یکی شود
                        ////اگر چند برگه چک باشد بایستی به ازای کلیه برگه ها سند ثبت شود
                        ////یعنی چک ارسال شده است
                        //if (Request.CashBoxOrBankOrCheque == null)
                        //{
                        //    clsDocumentDetails documentDetailsCheque = new clsDocumentDetails
                        //    {
                        //        DocumentId = DocumentId,
                        //        InsertDateTime = _now,
                        //        Description = Request.Description,
                        //        CreatorId = currentUserId,
                        //        DebtorAmount = 0,
                        //        CreditorAmount = dValue,
                        //        AccountingHeadId = From,
                        //    };
                        //    _context.DocumentDetailses.Add(documentDetailsCheque);
                        //}

                        if (Request.Off != null)
                        {
                            clsDocumentDetails documentDetailsOff = new clsDocumentDetails
                            {
                                DocumentId = DocumentId,
                                InsertDateTime = _now,
                                Description = Request.Description,
                                CreatorId = currentUserId,
                                DebtorAmount = 0,
                                CreditorAmount = Request.Off.Value,
                                Order = Order++,
                                AccountingHeadId = OffPriceId,
                            };
                            _context.DocumentDetailses.Add(documentDetailsOff);
                        }
                        break;
                    }

                case "paymentpay"://پرداخت هزینه
                    {
                        Guid From = Request.CashBoxOrBankOrCheque == true ? Request.CashBoxId != null ? Request.CashBoxId.Value : new Guid() :
                            Request.BankId != null ? Request.BankId.Value : new Guid();
                        //Guid DocumentId = Guid.NewGuid();
                        //clsDocument document = new clsDocument
                        //{
                        //    ID = DocumentId,
                        //    Date = _now,
                        //    Comment = Request.Description,
                        //    Number = Number,
                        //    CreatorId = currentUserId,
                        //    InsertDateTime = _now,
                        //    IsTemp = false,
                        //    Type = DocTypeId,
                        //};
                        //_context.Documents.Add(document);
                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = DocumentId,
                            InsertDateTime = _now,
                            Description = Request.Description,
                            CreatorId = currentUserId,
                            DebtorAmount = 0,
                            CreditorAmount = Request.Value,
                            Order = Order++,
                            AccountingHeadId = From,
                        };
                        _context.DocumentDetailses.Add(documentDetails);

                        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                        {
                            DocumentId = DocumentId,
                            InsertDateTime = _now,
                            Description = Request.Description,
                            CreatorId = currentUserId,
                            DebtorAmount = Request.Value,
                            CreditorAmount = 0,
                            Order = Order++,
                            AccountingHeadId = Request.AccountId1 != null ? Request.AccountId1.Value : new Guid(),
                        };
                        _context.DocumentDetailses.Add(documentDetails1);
                        break;
                    }
                case "recieveincome"://دریافت درآمد
                    {
                        Guid From = Request.CashBoxOrBankOrCheque == true ? Request.CashBoxId != null ? Request.CashBoxId.Value : new Guid() :
                            Request.BankId != null ? Request.BankId.Value : new Guid();
                        //Guid DocumentId = Guid.NewGuid();
                        //clsDocument document = new clsDocument
                        //{
                        //    ID = DocumentId,
                        //    Date = _now,
                        //    Comment = Request.Description,
                        //    Number = Number,
                        //    CreatorId = currentUserId,
                        //    InsertDateTime = _now,
                        //    IsTemp = false,
                        //    Type = DocTypeId,
                        //};
                        //_context.Documents.Add(document);
                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = DocumentId,
                            InsertDateTime = _now,
                            Description = Request.Description,
                            CreatorId = currentUserId,
                            DebtorAmount = Request.Value,
                            CreditorAmount = 0,
                            Order = Order++,
                            AccountingHeadId = From,
                        };
                        _context.DocumentDetailses.Add(documentDetails);

                        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                        {
                            DocumentId = DocumentId,
                            InsertDateTime = _now,
                            Description = Request.Description,
                            CreatorId = currentUserId,
                            DebtorAmount = 0,
                            CreditorAmount = Request.Value,
                            Order = Order++,
                            AccountingHeadId = Request.AccountId1 != null ? Request.AccountId1.Value : new Guid(),
                        };
                        _context.DocumentDetailses.Add(documentDetails1);
                        break;
                    }
                case "selectionofaccountparties"://انتخاب طرفین حساب
                    {
                        //Guid DocumentId = Guid.NewGuid();
                        //clsDocument document = new clsDocument
                        //{
                        //    ID = DocumentId,
                        //    Date = _now,
                        //    Comment = Request.Description,
                        //    Number = Number,
                        //    CreatorId = currentUserId,
                        //    InsertDateTime = _now,
                        //    IsTemp = false,
                        //    Type = DocTypeId,
                        //};
                        //_context.Documents.Add(document);
                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = DocumentId,
                            InsertDateTime = _now,
                            Description = Request.Description,
                            CreatorId = currentUserId,
                            DebtorAmount = 0,
                            CreditorAmount = Request.Value,
                            Order = Order++,
                            AccountingHeadId = Request.AccountId1 != null ? Request.AccountId1.Value : new Guid(),
                            UserInfoId = Request.UserId,
                        };
                        _context.DocumentDetailses.Add(documentDetails);

                        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                        {
                            DocumentId = DocumentId,
                            InsertDateTime = _now,
                            Description = Request.Description,
                            CreatorId = currentUserId,
                            DebtorAmount = Request.Value,
                            CreditorAmount = 0,
                            Order = Order++,
                            AccountingHeadId = Request.AccountId2 != null ? Request.AccountId2.Value : new Guid(),
                            UserInfoId = Request.UserId,
                        };
                        if (Request.BankFeeValue != null)
                        {
                            clsDocumentDetails documentDetailsSending = new clsDocumentDetails
                            {
                                DocumentId = DocumentId,
                                InsertDateTime = _now,
                                Description = Request.Description,
                                CreatorId = currentUserId,
                                DebtorAmount = 0,
                                Order = Order++,
                                CreditorAmount = Request.BankFeeValue == null ? 0 : Request.BankFeeValue.Value,
                                AccountingHeadId = Request.AccountId1 != null ? Request.AccountId1.Value : new Guid(),
                            };
                            _context.DocumentDetailses.Add(documentDetailsSending);

                            Guid AHBankFee = _context.AccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToLower() == "bankfee").AccountingHeadId;
                            clsDocumentDetails documentDetailsSending1 = new clsDocumentDetails
                            {
                                DocumentId = DocumentId,
                                InsertDateTime = _now,
                                Description = Request.Description,
                                CreatorId = currentUserId,
                                DebtorAmount = Request.BankFeeValue == null ? 0 : Request.BankFeeValue.Value,
                                CreditorAmount = 0,
                                Order = Order++,
                                AccountingHeadId = AHBankFee,
                            };
                            _context.DocumentDetailses.Add(documentDetailsSending1);
                        }
                        break;
                    }
                default:
                    break;
            }
        }
        //چک
        if (Request.lstAutoDocChequePaper != null)
        {
            if (Request.lstAutoDocChequePaper.Count != 0)
            {
                Guid currentAccountingHeadId = new Guid();
                List<clsAccountingHead> lstAccountingHead = _context.AccountingHeads.ToList();
                List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefaultForRecieptses = _context.AccountingHeadDefaultForRecieptses.Include(x => x.QuestionSetting).ToList();

                decimal dSumCheque = 0;
                //در صورتی که چک موجود باشد، به تعداد چکها بدهکاری ثبت میگردد
                foreach (var cheque in Request.lstAutoDocChequePaper)
                {
                    currentAccountingHeadId =
                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDPCHEQUET").AccountingHeadId;
                    clsDocumentDetails documentDetailsCheque = new clsDocumentDetails
                    {
                        DocumentId = DocumentId,
                        InsertDateTime = _now,
                        CreatorId = currentUserId,
                        UserInfoId = UserId,
                    };
                    dSumCheque += cheque.Value;
                    documentDetailsCheque.AccountingHeadId = currentAccountingHeadId;
                    documentDetailsCheque.Description =
                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                        "<div><span>" + User.FirstName + " " + User.LastName + "</span></div>" +
                        "<div><span> سند اتوماتیک </span></div>" +
                        "<div><span> چک به سریال " + cheque.SerialNumber + " به مبلغ " + cheque.Value + " تاریخ صدور " + cheque.IssuanceDate + " و تاریخ سررسید " + cheque.DueDate
                        + " </span></div>";
                    documentDetailsCheque.CreditorAmount = cheque.Value;
                    documentDetailsCheque.DebtorAmount = 0;
                    documentDetailsCheque.Order = Order++;
                    _context.DocumentDetailses.Add(documentDetailsCheque);

                    clsDocumentDetailsChequePaperReceived DocumentDetailsChequePaperReceived = new clsDocumentDetailsChequePaperReceived
                    {
                        DocumentDetailsId = documentDetailsCheque.ID,
                        OwnerCheque = cheque.OwnerCheque,
                        Value = cheque.Value,
                        UserId = cheque.UserId,
                        SerialNumber = cheque.SerialNumber,
                        AccountNum = cheque.AccountNum,
                        BackNumber = cheque.BackNumber,
                        BankId = cheque.BankId,
                        BranchName = cheque.BranchName,
                        IssuanceDate = cheque.IssuanceDate,
                        DueDate = cheque.DueDate,
                        InsertDateTime = _now,
                        CreatorId = currentUserId,
                        Description = cheque.Description,
                    };
                    _context.DocumentDetailsChequePaperReceiveds.Add(DocumentDetailsChequePaperReceived);
                }

                var currentAccountingHeadIdSumCheque =
                         lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPCHEQUET").AccountingHeadId;

                clsDocumentDetails documentDetailsSumCheque = new clsDocumentDetails
                {
                    DocumentId = DocumentId,
                    InsertDateTime = _now,
                    CreatorId = currentUserId,
                    UserInfoId = null,
                    Order = Order++,
                    CreditorAmount = 0,
                    DebtorAmount = dSumCheque,
                    AccountingHeadId = currentAccountingHeadIdSumCheque,
                    Description =
                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                        "<div><span>" + User.FirstName + " " + User.LastName + "</span></div>" +
                        "<div><span> سند اتوماتیک </span></div>" +
                        "<div><span>جمع کل مبلغ چک</span></div>",
                };
                _context.DocumentDetailses.Add(documentDetailsSumCheque);
            }
        }
        _context.SaveChanges();

        return new ResultDto()
        {
            IsSuccess = true,
            Message = "insert was done correctly",
        };
    }
}