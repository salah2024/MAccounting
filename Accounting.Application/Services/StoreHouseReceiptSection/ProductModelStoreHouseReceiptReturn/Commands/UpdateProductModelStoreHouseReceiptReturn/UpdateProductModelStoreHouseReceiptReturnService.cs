using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Commands.UpdateProductModelStoreHouseReceiptReturn;
using Accounting.Application.Services.Common.WorkFlowEvents;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Commands.InsertNewProductModelStoreHouseReceiptReturn;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Commands.UpdateProductModelStoreHouseReceiptReturn;

public class UpdateProductModelStoreHouseReceiptReturnService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    : IUpdateProductModelStoreHouseReceiptReturnService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();

    public async Task<ResultDto> UpdateProductModelStoreHouseReceiptReturn(UpdateProductModelStoreHouseReceiptReturnFrm request)
    {
        clsUserInfo currentUser = _context.Users.Single(x => x.Id == _userId);

        clsStoreHouseReceiptReturn StoreHouseReceiptReturn = await _context.StoreHouseReceiptReturns.FirstOrDefaultAsync(x => x.StoreHouseReceiptId == request.StoreHouseReceiptId);

        long lngcurrentReview = 1;
        Guid StoreHouseReceiptReturnHistoryId = Guid.NewGuid();
        var StoreHouseReceiptReturnHistory = new clsStoreHouseReceiptReturnHistory
        {
            ID = StoreHouseReceiptReturnHistoryId,
            StoreHouseReceiptReturnId = request.StoreHouseReceiptId,
            InsertDateTime = _now,
            CreatorId = _userId,
            Confirm = StoreHouseReceiptReturn.Confirm,
            review = StoreHouseReceiptReturn.review,
        };
        _context.StoreHouseReceiptReturnHistories.Add(StoreHouseReceiptReturnHistory);

        lngcurrentReview = StoreHouseReceiptReturn.review + 1;
        StoreHouseReceiptReturn.review = lngcurrentReview;

        clsStoreHouseReceipt StoreHouseReceipt = await _context.StoreHouseReceipts.SingleOrDefaultAsync(x => x.ID == request.StoreHouseReceiptId);
        if (StoreHouseReceipt != null)
        {
            if (StoreHouseReceipt.Confirm != true)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = ConstantKeys.RecordUnConfirmed //"this sell factor unconfirm"
                };
            }


            if (StoreHouseReceiptReturn != null)
            {
                if (StoreHouseReceiptReturn.Confirm == true)
                {
                    return new ResultDto
                    {
                        IsSuccess = false,
                        Message = ConstantKeys.RecordConfirmed //"this record confirmed already"
                    };
                }
            }
            else
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = ConstantKeys.RecordNotFound
                };
            }

            //کل محصولات جاری فاکتور بایستی ریویو آنها گرفته شود
            //و در جدول میانی تاریخچه فاکتور و محصولات فاکتور درج گردد
            //در این جدول درج میگردد
            //tblStoreHouseReceiptReturnHistoryProductModelStoreHouseReceiptReturnReview
            foreach (var item in StoreHouseReceiptReturn.productModelStoreHouseReceiptReturns)
            {
                clsStoreHouseReceiptReturnHistoryProductModelStoreHouseReceiptReturnReview SHRRHistoryPMReview = new clsStoreHouseReceiptReturnHistoryProductModelStoreHouseReceiptReturnReview
                {
                    StoreHouseReceiptReturnHistoryId = StoreHouseReceiptReturnHistoryId,
                    ProductModelStoreHouseReceiptReturnId = item.ID,
                    ProductModelStockSellFactorReturnReview = item.review,
                    InsertDateTime = _now,
                    CreatorId = _userId,
                };
                _context.StoreHouseReceiptReturnHistoryProductModelStoreHouseReceiptReturnReviews.Add(SHRRHistoryPMReview);
            }


            // غیر فعال کردن محصولات اضافی
            // داخل پایگاه داده محصول 1 و 2 و 3 وجود دارد
            // و محصولات که کاربر میفرستد 2 و 3 و 4 است
            // و چون محصول 1 توسط کاربر فرستاده نشده است پس باید محصول 1 را از جدول
            // سابقه محصول غیر فعال کنیم پس باید اختلاف این دو لیست را قبل از هر چیز محاسبه کنیم
            Guid StoreHouseReceiptReturnId = new Guid();
            List<Guid> lstExistPMSFRIds = new List<Guid>();
            List<Guid> lstRequestPMSSFRIds = new List<Guid>();
            List<clsProductModelStoreHouseReceiptReturn> lstPMSSFR = await _context.ProductModelStoreHouseReceiptReturns.Include(x => x.StoreHouseReceiptReturn).Where(x => x.StoreHouseReceiptReturn.StoreHouseReceiptId == request.StoreHouseReceiptId).ToListAsync();
            if (lstPMSSFR.Count > 0)
            {
                StoreHouseReceiptReturnId = lstPMSSFR.Select(x => x.StoreHouseReceiptReturnId).First();
                lstExistPMSFRIds = lstPMSSFR.Select(x => x.ProductModelStoreHouseReceiptId).ToList();
                lstRequestPMSSFRIds = request.lstPMSSF.Select(x => x.ProductModelStoreHouseReceiptId).ToList();
            }
            var PMSSFRIdsToRemove = lstExistPMSFRIds.Except(lstRequestPMSSFRIds).ToList();
            List<clsProductModelStoreHouseReceiptReturn> PMSSFRToRemove = await _context.ProductModelStoreHouseReceiptReturns.Include(x => x.StoreHouseReceiptReturn).Where(x => x.StoreHouseReceiptReturn.StoreHouseReceiptId == request.StoreHouseReceiptId)
                .Where(x => PMSSFRIdsToRemove.Contains(x.ProductModelStoreHouseReceiptId)).ToListAsync();
            foreach (var PMSSR in PMSSFRToRemove)
            {
                PMSSR.RemoveDateTime = _now;
                PMSSR.IsDeleted = true;
                PMSSR.DeleterId = _userId;
            }
            // افزودن محصولات جدید
            // داخل پایگاه داده محصول 1 و 2 و 3 وجود دارد
            // و محصولاتی که کاربر میفرستد 2 و 3 و 4 است
            // و چون محصول 4 جزء محصولات حال حاضر نیست پس باید محصول 4 را به جدول اضافه کنیم
            var PMSFRIdsToAdd = lstRequestPMSSFRIds.Except(lstExistPMSFRIds).ToList();
            if (PMSFRIdsToAdd.Count > 0)
            {
                List<clsProductModelStoreHouseReceipt> lstPMSStoreHouseReceipt = await _context.ProductModelStoreHouseReceipts.Where(x => PMSFRIdsToAdd.Contains(x.ID)).ToListAsync();
                foreach (var item in lstPMSStoreHouseReceipt)
                {
                    long ReturnCount = request.lstPMSSF.Single(x => x.ProductModelStoreHouseReceiptId == item.ID).ReturnCount;
                    _context.ProductModelStoreHouseReceiptReturns.Add(new clsProductModelStoreHouseReceiptReturn
                    {
                        ProductModelStoreHouseReceiptId = item.ID,
                        InsertDateTime = _now,
                        CreatorId = _userId,
                        StoreHouseReceiptReturnId = StoreHouseReceiptReturnId,
                        AllCount = item.AllCount,
                        ReturnCount = ReturnCount,
                        review = 1
                    });
                }
            }
            //موارد حذف شده از لیست باقیمانده در دیتا بیس را کم میکنیم 
            List<Guid> lstRemainExistPMSFRIds = lstExistPMSFRIds.Except(PMSSFRIdsToRemove).ToList();
            ///موارد موجود ممکن است تعداد برگشت شان تغییر کرده باشد
            ///آنها را پیدا نموده و تعداد برگشت را آپدیت می کنیم
            List<clsProductModelStoreHouseReceiptReturn> lstPMSStoreHouseReceiptReturn = null;
            if (lstRemainExistPMSFRIds.Count > 0)
            {
                lstPMSStoreHouseReceiptReturn =
                    await _context.ProductModelStoreHouseReceiptReturns.Where(x => x.StoreHouseReceiptReturn.StoreHouseReceiptId == request.StoreHouseReceiptId)
                    .Where(x => lstRemainExistPMSFRIds.Contains(x.ProductModelStoreHouseReceiptId)).ToListAsync();
            }
            if (lstPMSStoreHouseReceiptReturn != null)
            {
                if (lstPMSStoreHouseReceiptReturn.Count > 0)
                {
                    foreach (var item in lstPMSStoreHouseReceiptReturn)
                    {
                        UpdateProductModelStoreHouseReceiptForSHRRDto updateProductModelStockStoreHouseReceiptForSFR = request.lstPMSSF.FirstOrDefault(x => x.ProductModelStoreHouseReceiptId == item.ProductModelStoreHouseReceiptId);
                        if (updateProductModelStockStoreHouseReceiptForSFR != null)
                        {
                            long ReturnCount = updateProductModelStockStoreHouseReceiptForSFR.ReturnCount;
                            if (ReturnCount != 0)
                            {
                                if (ReturnCount <= item.AllCount)
                                {
                                    item.ReturnCount = ReturnCount;
                                    item.UpdaterId = _userId;
                                    item.UpdateDateTime = _now;
                                }
                                else
                                {
                                    var PMS = _context.ProductModelStoreHouseReceipts.Include(x => x.ProductModel).ThenInclude(x => x.Product)
                                    .Where(x => x.ID == item.ProductModelStoreHouseReceiptId).Select(x => new InsertNewProductModelStoreHouseReceiptReturnProductModelStockDto
                                    {
                                        ProductModelName = x.ProductModel.Name,
                                        ProductName = x.ProductModel.Product.Name
                                    }).FirstOrDefault();

                                    string strPMSName = "";
                                    if (PMS != null)
                                    {
                                        strPMSName = PMS.ProductName + " - " + PMS.ProductModelName;
                                    }
                                    return new ResultDto
                                    {
                                        IsSuccess = false,
                                        Message = "one of item count is bigger than saved count, this item is " + strPMSName //تعداد یکی از آیتم ها بزرگتر از تعداد ثبت شده در فاکتور فروش است
                                    };
                                }
                            }
                        }
                    }
                }
                await _context.SaveChangesAsync();


                var qryWorkFollows = _context.WorkFollows.Where(x => x.WorkFollowType.Name.ToLower() == "returnback-StoreHouseReceipt").Select(item => new
                {
                    WFAD = item.WorkFollowActiveDeActiveDates.Where(x => x.Status == true).ToList()
                }).AsQueryable();
                var lstWorkFollows = qryWorkFollows.ToList();
                bool blnHasActiveWorkFlowForSHR = false;
                foreach (var item in lstWorkFollows)
                {
                    if (item.WFAD != null)
                    {
                        foreach (var wfad in item.WFAD)
                        {
                            if (wfad.Status == true)
                            {
                                blnHasActiveWorkFlowForSHR = true;
                                break;
                            }
                        }
                    }
                }

                ///گردش کار برای برگشت از فروش تعریف نشده است
                if (!blnHasActiveWorkFlowForSHR)
                {
                    //clsStoreHouseReceipt StoreHouseReceiptReturn = _context.StoreHouseReceipts.FirstOrDefault(x => x.ID == StoreHouseReceiptReturnId);
                    //if (StoreHouseReceiptReturn != null)
                    //{
                    //    ///برگشت از فروش تایید میشود
                    //    StoreHouseReceiptReturn.Confirm = true;
                    //    ///سند زده میشود
                    //   // StoreHouseReceiptReturnAutoDocumentingService.StoreHouseReceiptAutoDocumenting(_context, StoreHouseReceiptReturnId, _userId, _now);
                    //    _context.SaveChanges();
                    //}
                }
                else
                {
                    //جهت بررسی اینکه یکبار رویداد برای هر برگشت از فروش درج گردد
                    bool HasEventInserted = _context.WorkFollowEvents.Any(x => x.RecordId == StoreHouseReceiptReturnId);
                    if (!HasEventInserted)
                    {
                        WorkFlowEventInsertService workFlowEventInsert = new WorkFlowEventInsertService();
                        workFlowEventInsert.InsertWorkFlowEvent(_context, "returnback-StoreHouseReceipt", StoreHouseReceiptReturnId, currentUser);
                    }
                    _context.SaveChanges();
                }

                return new ResultDto
                {
                    IsSuccess = true,
                    Message = ConstantKeys.UpdateDoneSuccessfully
                };
            }
            else
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = ConstantKeys.RecordNotFound
                };
            }
        }
        else
        {
            return new ResultDto
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound //"current sell factor not found"
            };
        }
    }
}
