using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactorReturn.Commands.InsertNewProductModelSellFactorReturn;
using Accounting.Application.Services.Common.SellFactorReturnAutoDocumenting;
using Accounting.Application.Services.Common.WorkFlowEvents;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Commands.InsertNewProductModelSellFactorReturn;

public class InsertNewProductModelSellFactorReturnService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) :
    IInsertNewProductModelSellFactorReturnService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();

    public async Task<ResultDto> InsertNewProductModelSellFactorReturn(InsertNewProductModelSellFactorReturnFrm request)
    {
        if (request.lstPMSSF != null)
        {
            if (request.lstPMSSF.Count == 0)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "product model list is empty"
                };
            }
        }
        else
        {
            return new ResultDto
            {
                IsSuccess = false,
                Message = "product model list is empty"
            };
        }
        clsUserInfo currentUser = _context.Users.Single(x => x.Id == _userId);
        clsSellFactor SellFactor = await _context.SellFactors.SingleOrDefaultAsync(x => x.ID == request.SellFactorId);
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
            Guid sellFactorReturnId = Guid.NewGuid();
            clsSellFactorReturn sellFactorReturn = new clsSellFactorReturn
            {
                ID = sellFactorReturnId,
                InsertDateTime = _now,
                CreatorId = _userId,
                Confirm = null,
                SellFactorId = request.SellFactorId,
                review = 1,
            };
            _context.SellFactorReturns.Add(sellFactorReturn);

            List<Guid> lstPMSSFId = request.lstPMSSF.Select(x => x.ProductModelStockSellFactorId).ToList();
            List<clsProductModelStockSellFactor> lstPMSSellFactor = await _context.ProductModelStockSellFactors.Where(x => lstPMSSFId.Contains(x.ID)).ToListAsync();

            List<clsSellFactorReturn> lstSellFactorReturn = await _context.SellFactorReturns.Include(x => x.sellFactor).Where(x => x.SellFactorId == request.SellFactorId).ToListAsync();
            List<Guid> lstSFR = lstSellFactorReturn.Select(x => x.ID).ToList();
            List<clsProductModelStockSellFactorReturn> lstPMSSFR = await _context.ProductModelStockSellFactorReturns.Where(x => lstSFR.Contains(x.SellFactorReturnId)).ToListAsync();

            if (lstPMSSellFactor != null)
            {
                foreach (var item in lstPMSSellFactor)
                {
                    //long lngBeforeReturnCount = 0;
                    //foreach (var _PMSSFR in lstPMSSFR)
                    //{
                    //    if (item.ID == _PMSSFR.ProductModelStockSellFactorId)
                    //    {
                    //        lngBeforeReturnCount += _PMSSFR.ReturnCount;
                    //        //break;
                    //    }
                    //}
                    var currentPMSSF = request.lstPMSSF.Single(x => x.ProductModelStockSellFactorId == item.ID);
                    long ReturnCount = currentPMSSF.ReturnCount;
                    bool? IsWaste = currentPMSSF.IsWasteWareHouse;
                    //ReturnCount += lngBeforeReturnCount;
                    if (ReturnCount <= item.Count)
                    {
                        clsProductModelStockSellFactorReturn productModelStockSellFactorReturn = new clsProductModelStockSellFactorReturn
                        {
                            ProductModelStockSellFactorId = item.ID,
                            InsertDateTime = _now,
                            CreatorId = _userId,
                            SellFactorReturnId = sellFactorReturnId,
                            AllCount = item.Count,
                            ReturnCount = ReturnCount,
                            IsWaste = IsWaste,
                            review = 1
                        };
                        _context.ProductModelStockSellFactorReturns.Add(productModelStockSellFactorReturn);
                    }
                    else
                    {
                        var PMS = _context.ProductModelStocks.Include(x => x.ProductModel).ThenInclude(x => x.Product)
                            .Where(x => x.ID == item.ProductModelStockId).Select(x => new InsertNewProductModelSellFactorReturnProductModelStockDto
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
                    ///برگشت از فروش تایید میشود
                    sellFactorReturn.Confirm = true;
                    ///سند زده میشود
                    SellFactorReturnAutoDocumentingService2.SellFactorAutoDocumenting(_context, sellFactorReturnId, _userId, _now);
                    _context.SaveChanges();
                }
                else
                {
                    //جهت بررسی اینکه یکبار رویداد برای هر برگشت از فروش درج گردد
                    bool HasEventInserted = _context.WorkFollowEvents.Any(x => x.RecordId == sellFactorReturnId);
                    if (!HasEventInserted)
                    {
                        WorkFlowEventInsertService workFlowEventInsert = new WorkFlowEventInsertService();
                        workFlowEventInsert.InsertWorkFlowEvent(_context, "returnback-sellfactor", sellFactorReturnId, currentUser);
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
                Message = "product model not found in current sell factor"
            };
        }
        else
        {
            return new ResultDto
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound// "current sell factor not found"
            };
        }
    }
}
