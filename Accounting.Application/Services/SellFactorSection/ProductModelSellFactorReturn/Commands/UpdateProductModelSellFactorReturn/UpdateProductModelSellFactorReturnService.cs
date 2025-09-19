using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactorReturn.Commands.UpdateProductModelSellFactorReturn;
using Accounting.Application.Services.Common.SellFactorReturnAutoDocumenting;
using Accounting.Application.Services.Common.WorkFlowEvents;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Commands.InsertNewProductModelSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Commands.UpdateProductModelSellFactorReturn;

public class UpdateProductModelSellFactorReturnService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    : IUpdateProductModelSellFactorReturnService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();

    public async Task<ResultDto> UpdateProductModelSellFactorReturn(UpdateProductModelSellFactorReturnFrm request)
    {
        clsUserInfo currentUser = _context.Users.Single(x => x.Id == _userId);
        clsSellFactorReturn SellFactorReturn = await _context.SellFactorReturns.Include(x => x.productModelStockSellFactorReturns)
            .SingleOrDefaultAsync(x => x.ID == request.SellFactorReturnId);

        long lngcurrentReview = 1;
        Guid sellFactorReturnHistoryId = Guid.NewGuid();
        var sellFactorReturnHistory = new clsSellFactorReturnHistory
        {
            ID = sellFactorReturnHistoryId,
            SellFactorReturnId = request.SellFactorReturnId,
            InsertDateTime = _now,
            CreatorId = _userId,
            Confirm = SellFactorReturn.Confirm,
            review = SellFactorReturn.review,
        };
        _context.SellFactorReturnHistories.Add(sellFactorReturnHistory);

        lngcurrentReview = SellFactorReturn.review + 1;
        SellFactorReturn.review = lngcurrentReview;

        clsSellFactor SellFactor = await _context.SellFactors.SingleOrDefaultAsync(x => x.ID == SellFactorReturn.SellFactorId);
        if (SellFactor != null)
        {
            if (SellFactor.Confirm != true)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = ConstantKeys.RecordUnConfirmed //"this sell factor unconfirm"
                };
            }


            if (SellFactorReturn != null)
            {
                if (SellFactorReturn.Confirm == true)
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
            //tblSellFactorReturnHistoryProductModelStockSellFactorReturnReview
            foreach (var item in SellFactorReturn.productModelStockSellFactorReturns)
            {
                clsSellFactorReturnHistoryProductModelStockSellFactorReturnReview SFRHistoryPMReview = new clsSellFactorReturnHistoryProductModelStockSellFactorReturnReview
                {
                    SellFactorReturnHistoryId = sellFactorReturnHistoryId,
                    ProductModelStockSellFactorReturnId = item.ID,
                    ProductModelStockSellFactorReturnReview = item.review,
                    InsertDateTime = _now,
                    CreatorId = _userId,
                };
                _context.SellFactorReturnHistoryProductModelStockSellFactorReturnReviews.Add(SFRHistoryPMReview);
            }

            // غیر فعال کردن محصولات اضافی
            // داخل پایگاه داده محصول 1 و 2 و 3 وجود دارد
            // و محصولات که کاربر میفرستد 2 و 3 و 4 است
            // و چون محصول 1 توسط کاربر فرستاده نشده است پس باید محصول 1 را از جدول
            // سابقه محصول غیر فعال کنیم پس باید اختلاف این دو لیست را قبل از هر چیز محاسبه کنیم
            Guid SellFactorReturnId = new Guid();
            List<Guid> lstExistPMSFRIds = new List<Guid>();
            List<Guid> lstRequestPMSSFRIds = new List<Guid>();
            List<clsProductModelStockSellFactorReturn> lstPMSSFR = await _context.ProductModelStockSellFactorReturns.Include(x => x.SellFactorReturn).Where(x => x.SellFactorReturnId == request.SellFactorReturnId).ToListAsync();
            if (lstPMSSFR.Count > 0)
            {
                SellFactorReturnId = lstPMSSFR.Select(x => x.SellFactorReturnId).First();
                lstExistPMSFRIds = lstPMSSFR.Select(x => x.ProductModelStockSellFactorId).ToList();
                lstRequestPMSSFRIds = request.lstPMSSF.Select(x => x.ProductModelStockSellFactorId).ToList();
            }
            var PMSSFRIdsToRemove = lstExistPMSFRIds.Except(lstRequestPMSSFRIds).ToList();
            List<clsProductModelStockSellFactorReturn> PMSSFRToRemove = await _context.ProductModelStockSellFactorReturns.Include(x => x.SellFactorReturn).Where(x => x.SellFactorReturnId == request.SellFactorReturnId)
                .Where(x => PMSSFRIdsToRemove.Contains(x.ProductModelStockSellFactorId)).ToListAsync();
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
                List<clsProductModelStockSellFactor> lstPMSSellFactor = await _context.ProductModelStockSellFactors.Where(x => PMSFRIdsToAdd.Contains(x.ID)).ToListAsync();
                foreach (var item in lstPMSSellFactor)
                {
                    long ReturnCount = request.lstPMSSF.Single(x => x.ProductModelStockSellFactorId == item.ID).ReturnCount;
                    _context.ProductModelStockSellFactorReturns.Add(new clsProductModelStockSellFactorReturn
                    {
                        ProductModelStockSellFactorId = item.ID,
                        InsertDateTime = _now,
                        CreatorId = _userId,
                        SellFactorReturnId = SellFactorReturnId,
                        AllCount = item.Count,
                        ReturnCount = ReturnCount,
                        review = 1
                    });
                }
            }
            //موارد حذف شده از لیست باقیمانده در دیتا بیس را کم میکنیم 
            List<Guid> lstRemainExistPMSFRIds = lstExistPMSFRIds.Except(PMSSFRIdsToRemove).ToList();
            ///موارد موجود ممکن است تعداد برگشت شان تغییر کرده باشد
            ///آنها را پیدا نموده و تعداد برگشت را آپدیت می کنیم
            List<clsProductModelStockSellFactorReturn> lstPMSSellFactorReturn = null;
            if (lstRemainExistPMSFRIds.Count > 0)
            {
                lstPMSSellFactorReturn =
                    await _context.ProductModelStockSellFactorReturns.Where(x => x.SellFactorReturnId == request.SellFactorReturnId)
                    .Where(x => lstRemainExistPMSFRIds.Contains(x.ProductModelStockSellFactorId)).ToListAsync();
            }

            List<clsSellFactorReturn> lstSellFactorReturn = await _context.SellFactorReturns.Include(x => x.sellFactor).Where(x => x.SellFactorId == SellFactorReturn.SellFactorId).ToListAsync();
            List<Guid> lstSFR = lstSellFactorReturn.Select(x => x.ID).ToList();
            List<clsProductModelStockSellFactorReturn> lstPMSSFR1 = await _context.ProductModelStockSellFactorReturns.Where(x => lstSFR.Contains(x.SellFactorReturnId)).ToListAsync();

            if (lstPMSSellFactorReturn != null)
            {
                if (lstPMSSellFactorReturn.Count > 0)
                {
                    foreach (var item in lstPMSSellFactorReturn)
                    {
                        UpdateProductModelStockSellFactorForSFRDto updateProductModelStockSellFactorForSFR = request.lstPMSSF.FirstOrDefault(x => x.ProductModelStockSellFactorId == item.ProductModelStockSellFactorId);
                        if (updateProductModelStockSellFactorForSFR != null)
                        {
                            long ReturnCount = updateProductModelStockSellFactorForSFR.ReturnCount;
                            bool? IsWaste = updateProductModelStockSellFactorForSFR.IsWasteWareHouse;
                            if (ReturnCount != 0)
                            {
                                if (ReturnCount <= item.AllCount)
                                {
                                    item.ReturnCount = ReturnCount;
                                    item.IsWaste = IsWaste;
                                    item.UpdaterId = _userId;
                                    item.UpdateDateTime = _now;
                                    item.review = item.review + 1;
                                }
                                else
                                {
                                    var PMS = _context.ProductModelStockSellFactors.Include(x => x.ProductModelStock).ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product)
                                    .Where(x => x.ID == item.ProductModelStockSellFactorId).Select(x => new InsertNewProductModelSellFactorReturnProductModelStockDto
                                    {
                                        ProductModelName = x.ProductModelStock.ProductModel.Name,
                                        ProductName = x.ProductModelStock.ProductModel.Product.Name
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


                var qryWorkFollows = _context.WorkFollows.Where(x => x.WorkFollowType.Name.ToLower() == "returnback-sellfactor").Select(item => new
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
                    clsSellFactorReturn sellFactorReturn = _context.SellFactorReturns.FirstOrDefault(x => x.ID == SellFactorReturnId);
                    if (sellFactorReturn != null)
                    {
                        ///برگشت از فروش تایید میشود
                        sellFactorReturn.Confirm = true;
                        ///سند زده میشود
                        SellFactorReturnAutoDocumentingService2.SellFactorAutoDocumenting(_context, SellFactorReturnId, _userId, _now);
                        _context.SaveChanges();
                    }
                }
                else
                {
                    //جهت بررسی اینکه یکبار رویداد برای هر برگشت از فروش درج گردد
                    bool HasEventInserted = _context.WorkFollowEvents.Any(x => x.RecordId == SellFactorReturnId);
                    if (!HasEventInserted)
                    {
                        WorkFlowEventInsertService workFlowEventInsert = new WorkFlowEventInsertService();
                        workFlowEventInsert.InsertWorkFlowEvent(_context, "returnback-sellfactor", SellFactorReturnId, currentUser);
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
