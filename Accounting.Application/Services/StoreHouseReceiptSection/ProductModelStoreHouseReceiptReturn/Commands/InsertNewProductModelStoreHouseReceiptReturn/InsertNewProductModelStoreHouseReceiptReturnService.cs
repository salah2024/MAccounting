using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Commands.InsertNewProductModelStoreHouseReceiptReturn;
using Accounting.Application.Services.Common.WorkFlowEvents;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Accounting.Application.Services.Common.StorehouseReceiptReturnAutoDocumenting;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Commands.InsertNewProductModelStoreHouseReceiptReturn;

public class InsertNewProductModelStoreHouseReceiptReturnService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService, IMapper mapper) :
    IInsertNewProductModelStoreHouseReceiptReturnService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly IMapper _mapper = mapper;

    public async Task<ResultDto> InsertNewProductModelStoreHouseReceiptReturn(InsertNewProductModelStoreHouseReceiptReturnFrm request)
    {
        clsUserInfo currentUser = _context.Users.Single(x => x.Id == _userId);
        clsStoreHouseReceipt StoreHouseReceipt = await _context.StoreHouseReceipts.SingleOrDefaultAsync(x => x.ID == request.StoreHouseReceiptId);
        if (StoreHouseReceipt != null)
        {
            if (StoreHouseReceipt.Confirm != true)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = ConstantKeys.RecordUnConfirmed //"this buy factor unconfirm"
                };
            }
            Guid StoreHouseReceiptReturnId = Guid.NewGuid();
            clsStoreHouseReceiptReturn StoreHouseReceiptReturn = new clsStoreHouseReceiptReturn
            {
                ID = StoreHouseReceiptReturnId,
                InsertDateTime = _now,
                CreatorId = _userId,
                Confirm = false,
                StoreHouseReceiptId = request.StoreHouseReceiptId,
                review = 1
            };
            _context.StoreHouseReceiptReturns.Add(StoreHouseReceiptReturn);

            List<Guid> lstPMSSHRId = request.lstPMSSR.Select(x => x.ProductModelStoreHouseReceiptId).ToList();
            List<clsProductModelStoreHouseReceipt> lstPMStoreHouseReceipt = await _context.ProductModelStoreHouseReceipts.Where(x => lstPMSSHRId.Contains(x.ID)).ToListAsync();

            List<clsStoreHouseReceiptReturn> lstStoreHouseReceiptReturn = await _context.StoreHouseReceiptReturns.Include(x => x.storeHouseReceipt).Where(x => x.StoreHouseReceiptId == request.StoreHouseReceiptId).ToListAsync();
            List<Guid> lstSHR = lstStoreHouseReceiptReturn.Select(x => x.ID).ToList();
            List<clsProductModelStoreHouseReceiptReturn> lstPMSSHR = await _context.ProductModelStoreHouseReceiptReturns.Where(x => lstSHR.Contains(x.StoreHouseReceiptReturnId)).ToListAsync();

            if (lstPMStoreHouseReceipt != null)
            {
                foreach (var item in lstPMStoreHouseReceipt)
                {
                    //long lngBeforeReturnCount = 0;
                    //foreach (var _PMSSHR in lstPMSSHR)
                    //{
                    //    if (item.ID == _PMSSHR.ProductModelStoreHouseReceiptId)
                    //    {
                    //        lngBeforeReturnCount += _PMSSHR.ReturnCount;
                    //        break;
                    //    }
                    //}
                    var currentPMSSF = request.lstPMSSR.Single(x => x.ProductModelStoreHouseReceiptId == item.ID);
                    long ReturnCount = currentPMSSF.ReturnCount;
                    //ReturnCount += lngBeforeReturnCount;
                    if (ReturnCount <= item.AllCount)
                    {
                        clsProductModelStoreHouseReceiptReturn productModelStoreHouseReceiptReturn = new clsProductModelStoreHouseReceiptReturn
                        {
                            ProductModelStoreHouseReceiptId = item.ID,
                            InsertDateTime = _now,
                            CreatorId = _userId,
                            StoreHouseReceiptReturnId = StoreHouseReceiptReturnId,
                            AllCount = item.AllCount,
                            ReturnCount = ReturnCount,
                            review = 1
                        };
                        _context.ProductModelStoreHouseReceiptReturns.Add(productModelStoreHouseReceiptReturn);
                    }
                    else
                    {
                        var PMS = _context.ProductModels.Include(x => x.Product)
                            .Where(x => x.ID == item.ProductModelId).Select(x => new InsertNewProductModelStoreHouseReceiptReturnProductModelStockDto
                            {
                                ProductModelName = x.Name,
                                ProductName = x.Product.Name
                            }).FirstOrDefault();
                        string strPMSName = "";
                        if (PMS != null)
                        {
                            strPMSName = PMS.ProductName + " - " + PMS.ProductModelName;
                        }
                        return new ResultDto
                        {
                            IsSuccess = false,
                            Message = "one of item count is bigger than saved count, this item is " + strPMSName //تعداد یکی از آیتم ها بزرگتر از تعداد ثبت شده در فاکتور خرید است
                        };
                    }
                }

                await _context.SaveChangesAsync();

                var qryWorkFollows = _context.WorkFollows.Where(x => x.WorkFollowType.Name.ToLower() == "returnback-storehousereceipt").Select(item => new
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

                ///گردش کار برای برگشت از خرید تعریف نشده است
                if (!blnHasActiveWorkFlowForSHR)
                {
                    ///برگشت از خرید تایید میشود
                    StoreHouseReceiptReturn.Confirm = true;
                    ///سند زده میشود
                    StorehouseReceiptReturnAutoDocumentingService2.StorehouseReceiptReturnAutoDocumenting(_context, _mapper, StoreHouseReceiptReturn.ID, _userId, _now);
                    _context.SaveChanges();
                }
                else
                {
                    //جهت بررسی اینکه یکبار رویداد برای هر برگشت از خرید درج گردد
                    bool HasEventInserted = _context.WorkFollowEvents.Any(x => x.RecordId == StoreHouseReceiptReturnId);
                    if (!HasEventInserted)
                    {
                        WorkFlowEventInsertService workFlowEventInsert = new WorkFlowEventInsertService();
                        workFlowEventInsert.InsertWorkFlowEvent(_context, "returnback-storehousereceipt", StoreHouseReceiptReturnId, currentUser);
                    }
                    _context.SaveChanges();
                }

                return new ResultDto
                {
                    IsSuccess = true,
                    Message = ConstantKeys.InsertDoneSuccessfully
                };
            }
            return new ResultDto
            {
                IsSuccess = false,
                Message = "product model not found in current buy factor"
            };
        }
        else
        {
            return new ResultDto
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound// "current buy factor not found"
            };
        }
    }
}