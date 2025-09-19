using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertNewStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Media;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.StoreHouse;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Accounting.Domain.Entities.WorkFollow;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertNewStoreHouseReceipt;

public class InsertNewStoreHouseReceiptService : IInsertNewStoreHouseReceiptService
{
    private IDataBaseContext _context;
    private readonly Guid gCurrentUserId;
    private readonly DateTime _now;
    public InsertNewStoreHouseReceiptService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        gCurrentUserId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();
        _now = dateTimeService.GetDateTimeNow();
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
    public ResultDto<ResultInsertNewStoreHouseReceiptDto> InsertNewStoreHouseReceipt(InsertNewStoreHouseReceiptFrm reqFrm)
    {
        var currentUser = _context.Users.Where(x => x.Id == gCurrentUserId).FirstOrDefault();
        bool HasUser = _context.Users.Any(x => x.Id == reqFrm.UserInfoId);
        if (!HasUser)
        {
            return new ResultDto<ResultInsertNewStoreHouseReceiptDto>()
            {
                IsSuccess = false,
                Message = "the seller can not be found",
                Data = null
            };
        }

        string strStorehouseName = "";
        bool IsHasChild = _context.Storehouses.Any(x => x.ParentId == reqFrm.StorehouseId);
        if (IsHasChild)
        {
            clsStorehouse? Storehouse = _context.Storehouses.FirstOrDefault(x => x.ID == reqFrm.StorehouseId);
            if (Storehouse != null)
            {
                strStorehouseName = Storehouse.Name;
            }
            return new ResultDto<ResultInsertNewStoreHouseReceiptDto>()
            {
                IsSuccess = false,
                Message = "insert was not done correctly, storehouse selected is invalid, " + strStorehouseName,
                Data = null
            };
        }

        bool RepeatCode = _context.StoreHouseReceipts.Any(x => x.Code == reqFrm.Code);
        if (RepeatCode)
        {
            return new ResultDto<ResultInsertNewStoreHouseReceiptDto>()
            {
                IsSuccess = false,
                Message = "the entered code was repeated",
                Data = null
            };
        }
        if (reqFrm.lstAccountingHeadForStoreHouseReceipt != null)
        {
            if (reqFrm.lstAccountingHeadForStoreHouseReceipt.Count != 0)
            {
                bool blnCheckAHIsNotNode = false;
                string strAHIsNotNodeName = "";
                foreach (var reqForm in reqFrm.lstAccountingHeadForStoreHouseReceipt)
                {
                    bool hasChild = _context.AccountingHeads.Any(x => x.ParentId == reqForm.AccountingHeadId);
                    if (hasChild)
                    {
                        blnCheckAHIsNotNode = true;
                        clsAccountingHead? AH = _context.AccountingHeads.Where(x => x.ID == reqForm.AccountingHeadId).FirstOrDefault();
                        strAHIsNotNodeName += AH != null ? AH.Name : "" + " , ";
                    }
                }

                if (blnCheckAHIsNotNode)
                {
                    return new ResultDto<ResultInsertNewStoreHouseReceiptDto>()
                    {
                        IsSuccess = false,
                        Message = "the selected AccountingHead is not Node , " + strAHIsNotNodeName,
                        Data = null
                    };
                }
            }
        }
        clsStoreHouseReceipt StoreHouseReceipt = new clsStoreHouseReceipt()
        {
            Code = reqFrm.Code,
            StoreHouseReceiptDate = reqFrm.StoreHouseReceiptDate,
            SupplierFactorCode = reqFrm.SupplierFactorCode,
            ReceiptDate = reqFrm.ReceiptDate,
            StorehouseReceiptTypeId = reqFrm.StoreHouseReceiptTypeId,
            UserInfoId = reqFrm.UserInfoId,
            OffOnStoreHouseReceipt = reqFrm.OffOnStoreHouseReceipt,
            OffOnStoreHouseReceiptTypeId = reqFrm.OffOnStoreHouseReceiptTypeId,
            CarryPriceTypeId = reqFrm.CarryPriceTypeId,
            CarryPrice = reqFrm.CarryPrice,
            StoreHouseReceiptPayingTypeId = reqFrm.StoreHouseReceiptPayingTypeId,
            CreatorId = gCurrentUserId
            //DocumentNumber=reqFrm.NumOfDoc
        };

        /////
        ///جهت تایید پرداخت
        //List<clsBaseInfo> lstStorehouseReceiptPayingType = _context.BaseInfos.Include(x => x.BaseInfoType)
        //    .Where(x => x.BaseInfoType.Name == "StorehouseReceiptPayingType" &&(x.Name=="")).ToList();

        //if (reqFrm.StoreHouseReceiptPayingTypeId==)
        //{

        //}
        _context.StoreHouseReceipts.Add(StoreHouseReceipt);
        if (reqFrm.lstSHRDocs != null)
        {
            int intFileNum = 0;
            List<int> intFiles = new List<int>();
            List<clsStoreHouseReceiptDocsMedia> lstStoreHouseReceiptDocsMedia = _context.StoreHouseReceiptDocsMedias
                .Where(x => x.StorehouseReceiptId == StoreHouseReceipt.ID).OrderBy(x => x.Order).ToList();
            if (lstStoreHouseReceiptDocsMedia != null)
            {
                intFileNum = lstStoreHouseReceiptDocsMedia.Count + 1;
            }
            string DirectoryName = "Medias/StoreHouseReciept/" + StoreHouseReceipt.ID;

            Guid mediaTypeId = _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "mediatype" && x.Name.ToLower() == "photo")
                .Select(x => x.ID).FirstOrDefault();

            int Order = 0;
            if (lstStoreHouseReceiptDocsMedia != null)
                Order = lstStoreHouseReceiptDocsMedia.Count != 0 ? lstStoreHouseReceiptDocsMedia.Last().Order + 1 : 1;

            for (int j = 0; j < reqFrm.lstSHRDocs.Count - 1; j++)
            {
                for (int i = 0; i < reqFrm.lstSHRDocs[j].File.Count; i++)
                {
                    uploadFiles(reqFrm.lstSHRDocs[j].File[i], DirectoryName, intFileNum.ToString() + "_" + reqFrm.lstSHRDocs[j].File[i].FileName);
                    clsStoreHouseReceiptDocsMedia storeHouseReceiptDocsMedia = new clsStoreHouseReceiptDocsMedia()
                    {
                        Media = new clsMedia()
                        {
                            FilePath = DirectoryName,
                            FileName = intFileNum.ToString() + "_" + reqFrm.lstSHRDocs[j].File[i].FileName,
                            ContentType = reqFrm.lstSHRDocs[j].File[i].ContentType,
                            FileLength = reqFrm.lstSHRDocs[j].File[i].Length.ToString(),
                            MediaTypeId = mediaTypeId,
                            Description = reqFrm.lstSHRDocs[j].Description,
                        },
                        DocName = reqFrm.lstSHRDocs[j].DocName,
                        DocNum = reqFrm.lstSHRDocs[j].DocNum,
                        DocDate = reqFrm.lstSHRDocs[j].DocDate,
                        StorehouseReceiptId = StoreHouseReceipt.ID,
                        Order = Order++,
                        CreatorId = gCurrentUserId
                    };
                    _context.StoreHouseReceiptDocsMedias.Add(storeHouseReceiptDocsMedia);
                    intFiles.Add(intFileNum);
                    intFileNum++;
                }
            }
            _context.SaveChanges();


            //foreach (var item in reqFrm.lstSHRDocs)
            //{
            //    clsStoreHouseReceiptDocs storeHouseReceiptDocs = new clsStoreHouseReceiptDocs
            //    {
            //        StorehouseReceiptId = StoreHouseReceipt.ID,
            //        DocDate = item.DocDate,
            //        DocName = item.DocName,
            //        DocNum = item.DocNum,
            //        //DocTypeId = item.DocTypeId,
            //        Description = item.Description,
            //    };
            //    _context.StoreHouseReceiptDocses.Add(storeHouseReceiptDocs);
            //}
        }
        if (reqFrm.lstPayingTypeMix != null)
        {
            clsBaseInfo? StoreHouseReceiptPayingType = _context.BaseInfos.FirstOrDefault(x => x.ID == reqFrm.StoreHouseReceiptPayingTypeId);

            if (StoreHouseReceiptPayingType != null)
            {
                if (StoreHouseReceiptPayingType.Name == "Mixed")
                {
                    foreach (var item in reqFrm.lstPayingTypeMix)
                    {
                        if (item.lstAHSHRPM.Count != 0)
                        {
                            bool blnCheckAHIsNotNode = false;
                            string strAHIsNotNodeName = "";
                            foreach (var reqForm in item.lstAHSHRPM)
                            {
                                bool hasChild = _context.AccountingHeads.Any(x => x.ParentId == reqForm.AccountingHeadId);
                                if (hasChild)
                                {
                                    blnCheckAHIsNotNode = true;
                                    clsAccountingHead? AH = _context.AccountingHeads.Where(x => x.ID == reqForm.AccountingHeadId).FirstOrDefault();
                                    strAHIsNotNodeName += AH != null ? AH.Name : "" + " , ";
                                }
                            }

                            if (blnCheckAHIsNotNode)
                            {
                                return new ResultDto<ResultInsertNewStoreHouseReceiptDto>()
                                {
                                    IsSuccess = false,
                                    Message = "the selected AccountingHead is not Node , " + strAHIsNotNodeName,
                                    Data = null
                                };
                            }
                        }
                    }
                }
            }
        }

        if (reqFrm.OtherCurrencyTypeId != null)
        {
            var QuestionSetting = _context.QuestionSettings
                .Where(x => x.Abbreviation.ToUpper() == "CCCS")
                .Select(QS => new QuestionSettingCurrentCurrencyForInsertStoreHouseReceiptDto
                {
                    CurrencyTypeId = QS.Settings.First().AnswerInBaseInfoId,
                }).FirstOrDefault();

            if (QuestionSetting != null)
            {
                if (reqFrm.OtherCurrencyTypeId != QuestionSetting.CurrencyTypeId)
                {
                    clsStoreHouseReceiptOtherCurrency productModelStoreHouseReceiptOtherCurrency
                        = new clsStoreHouseReceiptOtherCurrency
                        {
                            StoreHouseReceiptId = StoreHouseReceipt.ID,
                            CurrencyTypeId = reqFrm.OtherCurrencyTypeId,
                            CreatorId = gCurrentUserId
                        };
                    _context.StoreHouseReceiptOtherCurrencies.Add(productModelStoreHouseReceiptOtherCurrency);
                }
            }
        }

        if (reqFrm.lstStoreHouseReceiptChequePaper != null)
        {
            foreach (var SHRChequePaper in reqFrm.lstStoreHouseReceiptChequePaper)
            {
                clsStorehouseReceiptChequePaper storehouseReceiptChequePaper
                    = new clsStorehouseReceiptChequePaper
                    {
                        ChequePaperId = SHRChequePaper.ChequePaperId,
                        StorehouseReceiptId = StoreHouseReceipt.ID,
                        IsChequeOfDay = SHRChequePaper.IsChequeOfDay,
                        IssuanceDate = SHRChequePaper.IssuanceDate,
                        DueDate = SHRChequePaper.DueDate,
                        CreatorId = gCurrentUserId
                    };
                _context.StorehouseReceiptChequePapers.Add(storehouseReceiptChequePaper);
            }
        }

        if (reqFrm.lstAccountingHeadForStoreHouseReceipt != null)
        {
            List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefault =
                _context.AccountingHeadDefaultForRecieptses.Where(x => x.IsActive == true).ToList();

            if (reqFrm.lstAccountingHeadForStoreHouseReceipt.Count != 0)
            {
                foreach (var reqForm in reqFrm.lstAccountingHeadForStoreHouseReceipt)
                {
                    foreach (var item in lstAccountingHeadDefault)
                    {
                        if (reqForm.QuestionSettingId == item.QuestionSettingId)
                        {
                            if (reqForm.AccountingHeadId != item.AccountingHeadId)//Default is Changes
                            {
                                clsAccountingHeadStoreHouseReceipt accountingHeadStoreHouseReceipt = new clsAccountingHeadStoreHouseReceipt
                                {
                                    QuestionSettingId = reqForm.QuestionSettingId,
                                    AccountingHeadId = reqForm.AccountingHeadId,
                                    StoreHouseReceiptId = StoreHouseReceipt.ID,
                                    CreatorId = gCurrentUserId
                                };
                                _context.AccountingHeadStoreHouseReceipts.Add(accountingHeadStoreHouseReceipt);
                            }
                        }
                    }
                }
            }
        }

        if (reqFrm.lstPayingTypeMix != null)
        {
            List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefault =
                _context.AccountingHeadDefaultForRecieptses.Where(x => x.IsActive == true).ToList();

            if (reqFrm.lstPayingTypeMix.Count != 0)
            {
                foreach (var PayingTypeMix in reqFrm.lstPayingTypeMix)
                {
                    Guid StoreHouseReceiptPayingTypeMixedID = Guid.NewGuid();
                    clsStoreHouseReceiptPayingTypeMixed storeHouseReceiptPayingTypeMixed
                        = new clsStoreHouseReceiptPayingTypeMixed
                        {
                            ID = StoreHouseReceiptPayingTypeMixedID,
                            StoreHouseReceiptId = StoreHouseReceipt.ID,
                            PayingTypeId = PayingTypeMix.PayingTypeId,
                            ValuePrice = PayingTypeMix.ValuePrice,
                            CreatorId = gCurrentUserId
                        };
                    _context.StoreHouseReceiptPayingTypeMixeds.Add(storeHouseReceiptPayingTypeMixed);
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
                    foreach (var AHSHRPM in PayingTypeMix.lstAHSHRPM)
                    {
                        foreach (var item in lstAccountingHeadDefault)
                        {
                            if (AHSHRPM.QuestionSettingId == item.QuestionSettingId)
                            {
                                if (AHSHRPM.AccountingHeadId != item.AccountingHeadId)//Default is Changes
                                {
                                    clsAccountingHeadStoreHouseReceiptPayingTypeMixed accountingHeadStoreHouseReceiptPayingTypeMixed = new clsAccountingHeadStoreHouseReceiptPayingTypeMixed
                                    {
                                        QuestionSettingId = AHSHRPM.QuestionSettingId,
                                        AccountingHeadId = AHSHRPM.AccountingHeadId,
                                        StoreHouseReceiptPayingTypeMixedId = StoreHouseReceiptPayingTypeMixedID,
                                        CreatorId = gCurrentUserId
                                    };
                                    _context.AccountingHeadStoreHouseReceiptPayingTypeMixeds.Add(accountingHeadStoreHouseReceiptPayingTypeMixed);
                                }
                            }
                        }
                    }
                    if (PayingTypeMix.lstPayingTypeMixChequePaper != null)
                    {
                        foreach (var PTMChequePaper in PayingTypeMix.lstPayingTypeMixChequePaper)
                        {
                            clsStoreHouseReceiptPayingTypeMixedChequePaper storeHouseReceiptPayingTypeMixedChequePaper
                                = new clsStoreHouseReceiptPayingTypeMixedChequePaper
                                {
                                    ChequePaperId = PTMChequePaper.ChequePaperId,
                                    StorehouseReceiptPayingTypeMixedId = StoreHouseReceiptPayingTypeMixedID,
                                    IsChequeOfDay = PTMChequePaper.IsChequeOfDay,
                                    IssuanceDate = PTMChequePaper.IssuanceDate,
                                    DueDate = PTMChequePaper.DueDate,
                                    CreatorId = gCurrentUserId
                                };
                            _context.StoreHouseReceiptPayingTypeMixedChequePapers.Add(storeHouseReceiptPayingTypeMixedChequePaper);
                        }
                    }
                }
            }
        }

        clsWorkFollow? WorkFollow = _context.WorkFollows.Include(x => x.WorkFollowActiveDeActiveDates)
            .Include(x => x.WorkFollowLevels)
            .Where(x => x.WorkFollowType.Name.ToLower() == "buyfactor-storehousereceipt"
                        && x.WorkFollowActiveDeActiveDates.Where(x => x.EndDate == null).First().Status == true
            ).FirstOrDefault();

        if (WorkFollow != null)
        {
            List<clsWorkFollowLevel> lstWorkFollowLevels =
                _context.WorkFollowLevels.Where(x => x.WorkFollowId == WorkFollow.ID).OrderBy(x => x.Order).ToList();
            if (lstWorkFollowLevels.Count != 0)
            {
                clsWorkFollowEvent workFollowEvent = new clsWorkFollowEvent
                {
                    WorkFollowId = WorkFollow.ID,
                    RecordId = StoreHouseReceipt.ID,
                    CreatorId = gCurrentUserId
                };
                _context.WorkFollowEvents.Add(workFollowEvent);

                clsWorkFollowEventState workFollowEventState = new clsWorkFollowEventState
                {
                    Title = "New StoreHouseReceipt",
                    Description = " new StorehouseReceipt was registered by " + (currentUser != null ? currentUser.FirstName + " " + currentUser.LastName : ""),
                    ////یک حواله انبار (فاکتور خرید) جدید توسط ... ثبت گردید
                    Confirm = null,
                    IsView = false,
                    WorkFollowEventId = workFollowEvent.ID,
                    WorkFollowLevelNum = lstWorkFollowLevels.First().Order,
                    UserConfirmRejectId = null,
                    UserViewer = null,
                    CreatorId = gCurrentUserId
                };
                _context.WorkFollowEventStates.Add(workFollowEventState);
            }
        }
        _context.SaveChanges();

        string strMessage = ConstantKeys.InsertDoneSuccessfully; //"insert was done correctly";
        return new ResultDto<ResultInsertNewStoreHouseReceiptDto>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = new ResultInsertNewStoreHouseReceiptDto()
            {
                StoreHouseReceiptId = StoreHouseReceipt.ID
            }
        };
    }
}