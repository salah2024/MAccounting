using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Commands.UpdateDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Cost;
using Microsoft.EntityFrameworkCore;
using Accounting.Domain.Entities.Document;
using Accounting.Application.Services.Common.Dto;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Commands.UpdateDocumentDetails;

public class UpdateDocumentDetailsService : IUpdateDocumentDetailsService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;

    public UpdateDocumentDetailsService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }
    public ResultDto UpdateDocumentDetails(UpdateDocumentDetailsFrm reqFrm)
    {
        var UserId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var _now = _dateTimeService.GetDateTimeNow();
        var result = _context.DocumentDetailses.Include(x => x.DocumentDetailsCostCenter).FirstOrDefault(c => c.ID == reqFrm.DocumentDetailsId);
        if (result != null)
        {
            clsDocument document = _context.Documents.FirstOrDefault(x => x.ID == result.DocumentId);
            clsDocumentDetailsHistory documentDetailsHistory = new clsDocumentDetailsHistory
            {
                DocumentDetailsId = result.ID,
                DocumentId = document.ID,
                AccountingHeadId = result.AccountingHeadId,
                UserInfoId = result.UserInfoId,
                DebtorAmount = result.DebtorAmount,
                CreditorAmount = result.CreditorAmount,
                Description = result.Description,
                InsertDateTime = _now,
                CreatorId = UserId,
                Order = result.Order,
                Review = result.Review,
                DocumentReviewNumber = document.review
            };
            _context.DocumentDetailsHistories.Add(documentDetailsHistory);

            long lngReview = result.Review + 1;
            result.AccountingHeadId = reqFrm.AccountingHeadId;
            result.UserInfoId = reqFrm.UserInfoId;
            result.DebtorAmount = reqFrm.DebtorAmount;
            result.CreditorAmount = reqFrm.CreditorAmount;
            result.Description = reqFrm.Description;
            result.UpdateDateTime = _now;
            result.UpdaterId = UserId;
            result.Review = lngReview;
            //result.DocumentReviewNumber = document.review;

            List<clsDocumentDetailsChequePaperPaid> lstDDCPP = _context.DocumentDetailsChequePaperPaids.Where(x => x.DocumentDetailsId == result.ID).ToList();
            if (lstDDCPP != null)
            {
                foreach (var item in lstDDCPP)
                {
                    item.DeleterId = UserId;
                    item.RemoveDateTime = _now;
                    item.IsDeleted = true;
                }
            }

            if (reqFrm.lstDocumentDetailsChequePaperPaied != null)
            {
                foreach (var cheque in reqFrm.lstDocumentDetailsChequePaperPaied)
                {
                    clsDocumentDetailsChequePaperPaid documentDetailsChequePaperPaid = new clsDocumentDetailsChequePaperPaid
                    {
                        DocumentDetailsId = result.ID,
                        ChequePaperId = cheque.ChequePaperId,
                        CreatorId = UserId,
                        DueDate = cheque.DueDate,
                        IssuanceDate = cheque.IssuanceDate,
                        InsertDateTime = _now,
                        IsChequeOfDay = cheque.IsChequeOfDay,
                        Value = cheque.Value
                    };
                    _context.DocumentDetailsChequePaperPaids.Add(documentDetailsChequePaperPaid);
                }
            }

            List<clsDocumentDetailsChequePaperReceived> lstDDCPR = _context.DocumentDetailsChequePaperReceiveds.Where(x => x.DocumentDetailsId == result.ID).ToList();
            if (lstDDCPR != null)
            {
                foreach (var item in lstDDCPR)
                {
                    item.DeleterId = UserId;
                    item.RemoveDateTime = _now;
                    item.IsDeleted = true;
                }
            }

            if (reqFrm.lstDocumentDetailsChequePaperReceived != null)
            {
                foreach (var cheque in reqFrm.lstDocumentDetailsChequePaperReceived)
                {
                    clsDocumentDetailsChequePaperReceived DocumentDetailsChequePaperReceived = new clsDocumentDetailsChequePaperReceived
                    {
                        DocumentDetailsId = result.ID,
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
                        CreatorId = UserId,
                        Description = cheque.Description,
                        DocumentDetailsReviewNumber = lngReview
                    };
                    _context.DocumentDetailsChequePaperReceiveds.Add(DocumentDetailsChequePaperReceived);
                }
            }

            foreach (var item in result.DocumentDetailsCostCenter)
            {
                item.DeleterId = UserId;
                item.IsDeleted = true;
                item.RemoveDateTime = _now;
            }
            foreach (var item in reqFrm.lstCostCenterItem)
            {
                clsDocumentDetailsCostCenter documentDetailsCostCenter = new clsDocumentDetailsCostCenter()
                {
                    CostCenterId = item.CostCenterItemId,
                    DocumentDetailsId = result.ID,
                    CreatorId = UserId,
                    InsertDateTime = _now,
                    DocumentDetailsReviewNumber = lngReview
                };
                _context.DocumentDetailsCostCenters.Add(documentDetailsCostCenter);
            }

            clsDocumentDetailsOtherCurrency? OtherCurrency = _context.DocumentDetailsOtherCurrencies.Where(x => x.DocumentDetailsId == reqFrm.DocumentDetailsId).FirstOrDefault();
            if (OtherCurrency != null)
            {
                //در صورتی که ارز ارسالی با ارزی که قبلا در سیستم درج شده است متفاوت باشد قبلی را حذف کن
                if (OtherCurrency.CurrencyTypeId != reqFrm.OtherCurrencyTypeId)
                {
                    OtherCurrency.RemoveDateTime = _now;
                    OtherCurrency.IsDeleted = true;
                    OtherCurrency.DeleterId = UserId;
                }
            }
            if (reqFrm.OtherCurrencyTypeId != null)
            {
                var QuestionSetting = _context.QuestionSettings
                    .Where(x => x.Abbreviation.ToUpper() == "CCCS")
                    .Select(QS => new CommonQuestionSettingCurrentCurrencyDto
                    {
                        CurrencyTypeId = QS.Settings.FirstOrDefault().AnswerInBaseInfoId,
                    }).FirstOrDefault();

                //در صورتی که ارز ارسالی با ارزی که قبلا در سیستم درج شده است متفاوت باشد و با ارز جاری سیستم یکی نباشد، ارز ارسالی را درج کن
                if (OtherCurrency != null)
                {
                    if ((reqFrm.OtherCurrencyTypeId != QuestionSetting.CurrencyTypeId) && (OtherCurrency.CurrencyTypeId != reqFrm.OtherCurrencyTypeId))
                    {
                        clsDocumentDetailsOtherCurrency documentDetailsOtherCurrency
                            = new clsDocumentDetailsOtherCurrency
                            {
                                DocumentDetailsId = reqFrm.DocumentDetailsId,
                                CurrencyTypeId = reqFrm.OtherCurrencyTypeId,
                                CreatorId = UserId,
                                InsertDateTime = _now,
                                DocumentDetailsReviewNumber = lngReview
                            };
                        _context.DocumentDetailsOtherCurrencies.Add(documentDetailsOtherCurrency);
                    }
                }
            }

            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = ConstantKeys.UpdateDoneSuccessfully //"Update was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound// "The record was not found"
            };
        }
    }
}