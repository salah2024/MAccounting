using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.Documents.Commands.UpdateDocument;
using Accounting.Application.Services.DocumentSection.Documents.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Document;
using Accounting.Application.Services.Common.Dto;
using Accounting.Application.Interface.DateTimeSection;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.DocumentSection.Documents.Commands.UpdateDocument;

public class UpdateDocumentService(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor) : IUpdateDocumentService
{
    private IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;

    public ResultDto UpdateDocument(UpdateDocumentFrm reqFrm)
    {
        CheckDocumentFields checkDocumentFields = new CheckDocumentFields(_context);
        DocumentFieldsDto documentFields = new DocumentFieldsDto
        {
            Number = reqFrm.Number,
            DocumentId = reqFrm.DocumentId,
        };

        ResultCheckDocumentFieldsDto resultCheckDocumentFields = checkDocumentFields.CheckIsNumberNotRepeat(documentFields);
        if (resultCheckDocumentFields.Status)
        {
            clsDocument? currentDocument = _context.Documents.Where(x => x.ID == reqFrm.DocumentId).FirstOrDefault();
            if (currentDocument != null)
            {
                clsDocumentHistory documentHistory = new clsDocumentHistory
                {
                    DocumentId = currentDocument.ID,
                    Date = currentDocument.Date,
                    Comment = currentDocument.Comment,
                    Type = currentDocument.Type,
                    factorType = currentDocument.factorType,
                    RecordId = currentDocument.RecordId,
                    IsDeleted = false,
                    CreatorId = _userId,
                    InsertDateTime = _now,
                    review = currentDocument.review
                };
                _context.DocumentHistories.Add(documentHistory);

                //کلیه جزییات سند را در جدول 
                //tblDocumentHistoryDocumentDetailsReview
                //ذخیره مینماید
                //جهت تاریخچه
                List<clsDocumentDetails> lstDD = _context.DocumentDetailses.Where(x => x.DocumentId == reqFrm.DocumentId).ToList();
                foreach (var item in lstDD)
                {
                    clsDocumentHistoryDocumentDetailsReview documentHistoryDocumentDetailsReview = new clsDocumentHistoryDocumentDetailsReview
                    {
                        DocumentDetailsId = item.ID,
                        DocumentHistoryId = documentHistory.ID,
                        DocumentDetailsReviewNumber = item.Review,
                        InsertDateTime = _now,
                        CreatorId = _userId,
                    };
                    _context.clsDocumentHistoryDocumentDetailsReviewes.Add(documentHistoryDocumentDetailsReview);
                }

                long lngReview = currentDocument.review + 1;
                currentDocument.Number = reqFrm.Number;
                currentDocument.Comment = reqFrm.Comment;
                currentDocument.UpdateDateTime = _now;
                currentDocument.UpdaterId = _userId;
                currentDocument.IsUpdate = true;
                currentDocument.Date = reqFrm.Date;
                currentDocument.review = lngReview;
                clsDocumentOtherCurrency? OtherCurrency = _context.DocumentOtherCurrencies.Where(x => x.DocumentId == reqFrm.DocumentId).FirstOrDefault();
                if (OtherCurrency != null)
                {
                    //در صورتی که ارز ارسالی با ارزی که قبلا در سیستم درج شده است متفاوت باشد قبلی را حذف کن
                    if (OtherCurrency.CurrencyTypeId != reqFrm.OtherCurrencyTypeId)
                    {
                        OtherCurrency.RemoveDateTime = _now;
                        OtherCurrency.DeleterId = _userId;
                        OtherCurrency.IsDeleted = true;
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
                        if ((reqFrm.OtherCurrencyTypeId != QuestionSetting.CurrencyTypeId)
                            && (OtherCurrency.CurrencyTypeId != reqFrm.OtherCurrencyTypeId))
                        {
                            clsDocumentOtherCurrency documentOtherCurrency
                                = new clsDocumentOtherCurrency
                                {
                                    DocumentId = reqFrm.DocumentId,
                                    CurrencyTypeId = reqFrm.OtherCurrencyTypeId,
                                    CreatorId = _userId,
                                    InsertDateTime = _now,
                                    DocumentReviewNumber = lngReview
                                };
                            _context.DocumentOtherCurrencies.Add(documentOtherCurrency);
                        }
                    }
                }
                _context.SaveChanges();
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = ConstantKeys.UpdateDoneSuccessfully //"Update was successful"
                };
            }
            else
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = ConstantKeys.RecordNotFound //"The record was not found"
                };
            }
        }
        else
        {
            return new ResultDto
            {
                IsSuccess = false,
                Message = resultCheckDocumentFields.Message,
            };
        }
    }
}