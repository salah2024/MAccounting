using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.InsertNewSellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Commands.Common;
using Accounting.Application.Services.SellFactorSection.SellFactor.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Commands.InsertNewSellFactor;

public class InsertNewSellFactorService(IDataBaseContext context) : IInsertNewSellFactorService
{
    private IDataBaseContext _context = context;

    public ResultDto<ResultInsertNewSellFactorDto> InsertNewSellFactor(InsertNewSellFactorFrm request)
    {
        bool HasBuyer = _context.Users.Any(x => x.Id == request.BuyerId);
        if (!HasBuyer)
        {
            return new ResultDto<ResultInsertNewSellFactorDto>()
            {
                IsSuccess = false,
                Message = "the Buyer can not be fount",
                Data = null
            };
        }
        ///
        bool RepeatCode = _context.SellFactors.Any(x => x.Code == request.Code);
        if (RepeatCode)
        {
            return new ResultDto<ResultInsertNewSellFactorDto>()
            {
                IsSuccess = false,
                Message = "the entered code was repeated",
                Data = null
            };
        }

        clsBaseInfo SourceRequest = _context.BaseInfos.Where(x => x.Name.ToLower() == "innerwebSite" && x.BaseInfoType.Name.ToLower() == "sourcerequest").FirstOrDefault();
        clsSellFactor sellFactor = new clsSellFactor()
        {
            BuyerId = request.BuyerId,
            Code = request.Code,
            RecieptDate = request.ReceiptDate,
            OffOnSellFactor = request.OffOnSellFactor,
            OffOnSellFactorTypeId = request.OffOnSellFactorTypeId,
            SellFactorPayingTypeId = request.SellFactorPayingTypeId,
            DocumentNumber = request.DocumentNumber,
            SellFactorTypeId = request.SellFactorTypeId,
            SourceRequestId = SourceRequest.ID,
            VisitorId = request.VisitorToSellFactorId
        };
        _context.SellFactors.Add(sellFactor);

        //if (request.LstPayingTypeMixedForSellFactorInsert != null)
        //{
        //    clsBaseInfo SellFactorPayingType = _context.BaseInfos.FirstOrDefault(b => b.ID == request.SellFactorPayingTypeId);
        //    if (SellFactorPayingType.Name == "Mixed")
        //    {
        //        foreach (var item in request.LstPayingTypeMixedForSellFactorInsert)
        //        {
        //            clsSellFactorPayingTypeMixed sellFactorPayingTypeMixed = new clsSellFactorPayingTypeMixed()
        //            {
        //                SellFactorId = sellFactor.ID,
        //                PayingTypeId = item.PayingTypeId,
        //                ValuePrice = item.ValuePrice,
        //                //DocNum = item.DocNum
        //            };
        //            _context.SellFactorPayingTypeMixeds.Add(sellFactorPayingTypeMixed);
        //        }
        //    }
        //}

        if (request.OtherCurrencyTypeId != null)
        {
            var QuestionSetting = _context.QuestionSettings
                .Where(q => q.Abbreviation.ToUpper() == "CCCS")
                .Select(item => new QuestionSettingCurrentCurrencyForSellFactorInsertDto()
                {
                    CurrencyTypeId = item.Settings.FirstOrDefault().AnswerInBaseInfoId
                }).FirstOrDefault();

            if (request.OtherCurrencyTypeId != QuestionSetting.CurrencyTypeId)
            {
                clsSellFactorOtherCurrency sellFactorOtherCurrency = new clsSellFactorOtherCurrency()
                {
                    SellFactorId = sellFactor.ID,
                    CurrencyTypeId = request.OtherCurrencyTypeId,
                };
                _context.SellFactorOtherCurrencies.Add(sellFactorOtherCurrency);
            }
        }

        //if (request.VisitorToSellFactorId != null)
        //{
        //    clsSellFactorVisitor sellFactorVisitor = new clsSellFactorVisitor()
        //    {
        //        SellFactorId = sellFactor.ID,
        //        VisitorId = request.VisitorToSellFactorId,
        //    };
        //    _context.SellFactorVisitors.Add(sellFactorVisitor);
        //}

        if (request.AddRequesterAndReceiverToSellFactor != null)
        {
            clsSellFactorRequesterReceiver sellFactorRequesterReceiver =
                new clsSellFactorRequesterReceiver()
                {
                    SellFactorId = sellFactor.ID,
                    UserRequesterId = request.AddRequesterAndReceiverToSellFactor.UserRequesterId,
                    UserReceiverId = request.AddRequesterAndReceiverToSellFactor.UserReceiverId
                };
            _context.SellFactorRequesterReceivers.Add(sellFactorRequesterReceiver);
        }

        if (request.lstAccountingHeadForSellFactor != null)
        {
            if (request.lstAccountingHeadForSellFactor.Count != 0)
            {
                bool blnCheckAHIsNotNode = false;
                string strAHIsNotNodeName = "";
                foreach (var reqForm in request.lstAccountingHeadForSellFactor)
                {
                    bool hasChild = _context.AccountingHeads.Any(x => x.ParentId == reqForm.AccountingHeadId);
                    if (hasChild)
                    {
                        blnCheckAHIsNotNode = true;
                        clsAccountingHead AH = _context.AccountingHeads.Where(x => x.ID == reqForm.AccountingHeadId).FirstOrDefault();
                        strAHIsNotNodeName += AH.Name + " , ";
                    }
                }

                if (blnCheckAHIsNotNode)
                {
                    return new ResultDto<ResultInsertNewSellFactorDto>()
                    {
                        IsSuccess = false,
                        Message = "the selected AccountingHead is not Node , " + strAHIsNotNodeName,
                        Data = null
                    };
                }

                List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefault =
                    _context.AccountingHeadDefaultForRecieptses.Where(x => x.IsActive == true).ToList();

                if (request.lstAccountingHeadForSellFactor.Count != 0)
                {
                    foreach (var reqForm in request.lstAccountingHeadForSellFactor)
                    {
                        foreach (var item in lstAccountingHeadDefault)
                        {
                            if (reqForm.QuestionSettingId == item.QuestionSettingId)
                            {
                                if (reqForm.AccountingHeadId != item.AccountingHeadId)//Default is Changes
                                {
                                    clsAccountingHeadSellFactor accountingHeadSellFactor = new clsAccountingHeadSellFactor
                                    {
                                        QuestionSettingId = reqForm.QuestionSettingId,
                                        AccountingHeadId = reqForm.AccountingHeadId,
                                        SellFactorId = sellFactor.ID,
                                    };
                                    _context.AccountingHeadSellFactors.Add(accountingHeadSellFactor);
                                }
                            }
                        }
                    }
                }
            }
        }

        if (request.lstSellFactorChequePaper != null)
        {
            foreach (var ChequePaper in request.lstSellFactorChequePaper)
            {
                clsSellFactorChequePaper sellFactorChequePaper
                    = new clsSellFactorChequePaper
                    {
                        SellFactorId = sellFactor.ID,
                        BackNumber = ChequePaper.BackNumber,
                        Value = ChequePaper.Value,
                        SerialNumber = ChequePaper.SerialNumber,
                        UserId = ChequePaper.UserId,
                        OwnerCheque = ChequePaper.OwnerCheque,
                        BankId = ChequePaper.BankId,
                        BranchName = ChequePaper.BranchName,
                        AccountNum = ChequePaper.AccountNum,
                        IssuanceDate = ChequePaper.IssuanceDate,
                        DueDate = ChequePaper.DueDate,
                        Description = ChequePaper.Description
                    };
                _context.SellFactorChequePapers.Add(sellFactorChequePaper);
            }
        }

        if (request.LstPayingTypeMixedForSellFactorInsert != null)
        {
            clsBaseInfo SellFactorPayingType = _context.BaseInfos.FirstOrDefault(x => x.ID == request.SellFactorPayingTypeId);
            if (SellFactorPayingType.Name == "Mixed")
            {
                foreach (var item in request.LstPayingTypeMixedForSellFactorInsert)
                {
                    //clsSellFactorPayingTypeMixed sellFactorPayingTypeMixed = new clsSellFactorPayingTypeMixed()
                    //{
                    //    SellFactorId = sellFactor.ID,
                    //    PayingTypeId = item.PayingTypeId,
                    //    ValuePrice = item.ValuePrice,
                    //};
                    //_context.SellFactorPayingTypeMixeds.Add(sellFactorPayingTypeMixed);

                    if (item.lstAHSFPM.Count != 0)
                    {
                        bool blnCheckAHIsNotNode = false;
                        string strAHIsNotNodeName = "";
                        foreach (var reqForm in item.lstAHSFPM)
                        {
                            bool hasChild = _context.AccountingHeads.Any(x => x.ParentId == reqForm.AccountingHeadId);
                            if (hasChild)
                            {
                                blnCheckAHIsNotNode = true;
                                clsAccountingHead AH = _context.AccountingHeads.Where(x => x.ID == reqForm.AccountingHeadId).FirstOrDefault();
                                strAHIsNotNodeName += AH.Name + " , ";
                            }
                        }

                        if (blnCheckAHIsNotNode)
                        {
                            return new ResultDto<ResultInsertNewSellFactorDto>()
                            {
                                IsSuccess = false,
                                Message = "the selected AccountingHead is not Node , " + strAHIsNotNodeName,
                                Data = null
                            };
                        }
                    }
                }
            }

            List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefault =
                _context.AccountingHeadDefaultForRecieptses.Where(x => x.IsActive == true).ToList();

            if (request.LstPayingTypeMixedForSellFactorInsert.Count != 0)
            {
                foreach (var PayingTypeMix in request.LstPayingTypeMixedForSellFactorInsert)
                {
                    Guid SellFactorPayingTypeMixedID = Guid.NewGuid();
                    clsSellFactorPayingTypeMixed sellFactorPayingTypeMixed = new clsSellFactorPayingTypeMixed
                    {
                        ID = SellFactorPayingTypeMixedID,
                        SellFactorId = sellFactor.ID,
                        PayingTypeId = PayingTypeMix.PayingTypeId,
                        ValuePrice = PayingTypeMix.ValuePrice,
                    };
                    _context.SellFactorPayingTypeMixeds.Add(sellFactorPayingTypeMixed);
                    //foreach (var PTMDoc in PayingTypeMix.lstPTMDocs)
                    //{
                    //    clsStoreHouseReceiptPayingTypeMixedDocsMedia storeHouseReceiptPayingTypeMixedDocs
                    //        = new clsStoreHouseReceiptPayingTypeMixedDocsMedia
                    //        {
                    //            StoreHouseReceiptPayingTypeMixedId= StoreHouseReceiptPayingTypeMixedID,
                    //            DocName =PTMDoc.DocName,
                    //            DocDate=PTMDoc.DocDate,
                    //            Description=PTMDoc.Description,
                    //            DocTypeId= PTMDoc.DocTypeId,
                    //        };
                    //    _context.StoreHouseReceiptPayingTypeMixedDocses.Add(storeHouseReceiptPayingTypeMixedDocs);
                    //}
                    foreach (var AHSHRPM in PayingTypeMix.lstAHSFPM)
                    {
                        foreach (var item in lstAccountingHeadDefault)
                        {
                            if (AHSHRPM.QuestionSettingId == item.QuestionSettingId)
                            {
                                if (AHSHRPM.AccountingHeadId != item.AccountingHeadId)//Default is Changes
                                {
                                    clsAccountingHeadSellFactorPayingTypeMixed accountingHeadSellFactorPayingTypeMixed = new clsAccountingHeadSellFactorPayingTypeMixed
                                    {
                                        QuestionSettingId = AHSHRPM.QuestionSettingId,
                                        AccountingHeadId = AHSHRPM.AccountingHeadId,
                                        SellFactorPayingTypeMixedId = SellFactorPayingTypeMixedID,
                                    };
                                    _context.AccountingHeadSellFactorPayingTypeMixeds.Add(accountingHeadSellFactorPayingTypeMixed);
                                }
                            }
                        }
                    }
                    if (PayingTypeMix.lstPayingTypeMixChequePaper != null)
                    {
                        foreach (var PTMChequePaper in PayingTypeMix.lstPayingTypeMixChequePaper)
                        {
                            clsSellFactorPayingTypeMixedChequePaper sellFactorPayingTypeMixedChequePaper
                                = new clsSellFactorPayingTypeMixedChequePaper
                                {
                                    SellFactorPayingTypeMixedId = SellFactorPayingTypeMixedID,
                                    BackNumber = PTMChequePaper.BackNumber,
                                    Value = PTMChequePaper.Value,
                                    SerialNumber = PTMChequePaper.SerialNumber,
                                    UserId = PTMChequePaper.UserId,
                                    OwnerCheque = PTMChequePaper.OwnerCheque,
                                    BankId = PTMChequePaper.BankId,
                                    BranchName = PTMChequePaper.BranchName,
                                    AccountNum = PTMChequePaper.AccountNum,
                                    IssuanceDate = PTMChequePaper.IssuanceDate,
                                    DueDate = PTMChequePaper.DueDate,
                                    Description = PTMChequePaper.Description
                                };
                            _context.SellFactorPayingTypeMixedChequePapers.Add(sellFactorPayingTypeMixedChequePaper);
                        }
                    }
                }
            }
        }
        _context.SaveChanges();
        return new ResultDto<ResultInsertNewSellFactorDto>()
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertNewSellFactorDto()
            {
                SellFactorId = sellFactor.ID
            }
        };
    }
}