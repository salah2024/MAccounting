using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.InsertNewDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Cost;
using Accounting.Domain.Entities.Document;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Constants;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertNewStoreHouseReceiptTemp;

namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Commands.InsertDocumentDetails;

public class InsertNewDocumentDetailsService : IInsertNewDocumentDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    public InsertNewDocumentDetailsService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }

    private void uploadFiles(IFormFile Item, string DirectoryName, string FileName)
    {
        string FilePath = Path.Combine(DirectoryName);
        if (!Directory.Exists(FilePath))
            Directory.CreateDirectory(FilePath);
        var fileName = FileName;
        var filePath = Path.Combine(FilePath, fileName);
        using (FileStream fs = File.Create(filePath))
        {
            Item.CopyTo(fs);
        }
    }

    private void DeleteFizicalFiles(string DirectoryName)
    {
        DirectoryInfo di = new DirectoryInfo(DirectoryName);
        foreach (FileInfo fi in di.GetFiles())
        {
            fi.Delete();
        }
        di.Delete(true);
    }
    public ResultDto<ResultAddNewDocumentDetailsDto> InsertNewDocumentDetails(NewDocumentDetailsFrm request)
    {
        Guid gCurrentUserId = _httpContextAccessor.HttpContext.GetLoggedInUserId(); //Guid.Parse(resultGetTokenDto.UserId);
        DateTime _now = _dateTimeService.GetDateTimeNow();
        //Guid DDId = Guid.NewGuid();
        //clsUserInfo UserInfo = _context.UserInfos.FirstOrDefault(x => x.ID == request.UserInfoId);
        //if (UserInfo != null)
        //{
        bool boolHasChild = _context.AccountingHeads.Any(x => x.ParentId == request.AccountingHeadId);
        if (boolHasChild)
        {
            return new ResultDto<ResultAddNewDocumentDetailsDto>()
            {
                IsSuccess = false,
                Message = "the selected accountinghead not be node",//سرفصل انتخاب شده برگ نیست
                Data = null
            };
        }
        else
        {
            long lngDocumentDetailsReviewNumber = 1;
            clsDocument currentDocument = _context.Documents.FirstOrDefault(x => x.ID == request.DocumentId);
            clsDocumentDetails DocumentDetails = new clsDocumentDetails()
            {
                //ID = DDId,
                DocumentId = request.DocumentId,
                AccountingHeadId = request.AccountingHeadId,
                UserInfoId = request.UserInfoId,
                DebtorAmount = request.DebtorAmount,
                CreditorAmount = request.CreditorAmount,
                Description = request.Description,
                //Review = lngDocumentDetailsReviewNumber,
                //DocumentReviewNumber = currentDocument.review,
                InsertDateTime = _now,
                CreatorId = gCurrentUserId
            };
            _context.DocumentDetailses.Add(DocumentDetails);

            foreach (var item in request.lstCostCenterItem)
            {
                clsDocumentDetailsCostCenter documentDetailsCostCenter = new clsDocumentDetailsCostCenter()
                {
                    CostCenterId = item.CostCenterItemId,
                    DocumentDetailsId = DocumentDetails.ID,
                    InsertDateTime = _now,
                    CreatorId = gCurrentUserId,
                    DocumentDetailsReviewNumber = lngDocumentDetailsReviewNumber
                };
                _context.DocumentDetailsCostCenters.Add(documentDetailsCostCenter);
            }

            if (request.OtherCurrencyTypeId != null)
            {
                var QuestionSetting = _context.QuestionSettings
                    .Where(x => x.Abbreviation.ToUpper() == "CCCS")
                    .Select(QS => new QuestionSettingCurrentCurrencyForInsertStoreHouseReceiptDto
                    {
                        CurrencyTypeId = QS.Settings.FirstOrDefault().AnswerInBaseInfoId,
                    }).FirstOrDefault();

                if (request.OtherCurrencyTypeId != QuestionSetting.CurrencyTypeId)
                {
                    clsDocumentDetailsOtherCurrency documentDetailsOtherCurrency
                        = new clsDocumentDetailsOtherCurrency
                        {
                            DocumentDetailsId = DocumentDetails.ID,
                            CurrencyTypeId = request.OtherCurrencyTypeId,
                            CreatorId = gCurrentUserId,
                            InsertDateTime = _now,
                            DocumentDetailsReviewNumber = lngDocumentDetailsReviewNumber
                        };
                    _context.DocumentDetailsOtherCurrencies.Add(documentDetailsOtherCurrency);
                }
            }

            if (request.lstDocumentDetailsChequePaperReceived != null)
            {
                foreach (var cheque in request.lstDocumentDetailsChequePaperReceived)
                {
                    clsDocumentDetailsChequePaperReceived DocumentDetailsChequePaperReceived = new clsDocumentDetailsChequePaperReceived
                    {
                        DocumentDetailsId = DocumentDetails.ID,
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
                        CreatorId = gCurrentUserId,
                        Description = cheque.Description,
                        DocumentDetailsReviewNumber = lngDocumentDetailsReviewNumber
                    };
                    _context.DocumentDetailsChequePaperReceiveds.Add(DocumentDetailsChequePaperReceived);
                }
            }

            if (request.lstDocumentDetailsChequePaperPaied != null)
            {
                foreach (var cheque in request.lstDocumentDetailsChequePaperPaied)
                {
                    clsDocumentDetailsChequePaperPaid documentDetailsChequePaperPaid = new clsDocumentDetailsChequePaperPaid
                    {
                        DocumentDetailsId = DocumentDetails.ID,
                        ChequePaperId = cheque.ChequePaperId,
                        CreatorId = gCurrentUserId,
                        DueDate = cheque.DueDate,
                        IssuanceDate = cheque.IssuanceDate,
                        InsertDateTime = _now,
                        IsChequeOfDay = cheque.IsChequeOfDay,
                        Value = cheque.Value,
                        DocumentDetailsReviewNumber = lngDocumentDetailsReviewNumber
                    };
                    _context.DocumentDetailsChequePaperPaids.Add(documentDetailsChequePaperPaid);
                }
            }

            //int itemCount = 0;
            //foreach (var item in request.Files)
            //{
            //    itemCount++;
            //    string DirectoryName = "Docs/DocumentDetailsDocs/" + request.DocumentId + "/" + DDId.ToString();
            //    uploadFiles(item, DirectoryName, itemCount.ToString() + "_" + item.FileName);
            //    clsDocumentDetailsFiles documentDetailsFiles = new clsDocumentDetailsFiles()
            //    {
            //        FileNum = itemCount,
            //        FilePath = DirectoryName,
            //        DocumentDetailsId = DocumentDetails.ID,
            //        FileName = itemCount.ToString() + "_" + item.FileName,
            //        ContentType = item.ContentType,
            //        FileLength = item.Length.ToString()
            //    };
            //    _context.DocumentDetailsFileses.Add(documentDetailsFiles);
            //}
            _context.SaveChanges();
            return new ResultDto<ResultAddNewDocumentDetailsDto>()
            {
                IsSuccess = true,
                Message = ConstantKeys.InsertDoneSuccessfully, //"insert was done correctly",//درج بدرستی صورت گرفت
                Data = new ResultAddNewDocumentDetailsDto()
                {
                    DocumentDetailsId = DocumentDetails.ID,
                }
            };
        }
        //}
        //else
        //{
        //    return new ResultDto<ResultAddNewDocumentDetailsDto>()
        //    {
        //        IsSuccess = false,
        //        Message = "The submitted user is invalid",//کاربر ارسالی نامعتبر میباشد
        //        Data = new ResultAddNewDocumentDetailsDto()
        //    };
        //}
    }
}