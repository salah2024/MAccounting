using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetRangesSellPriceForSPPMRWithParentRange;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.BaseInfo;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetRangesSellPriceForSPPMRWithParentRange;



public class GetRangesSellPriceForSPPMRWithParentRangeService: IGetRangesSellPriceForSPPMRWithParentRangeService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetRangesSellPriceForSPPMRWithParentRangeService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultSellPriceForSPPMRWithParentRangeDto> GetRangesSellPriceForSPPMRWithParentRange(RangesSellPriceForSPPMRWithParentRangeDto Request)
    {
        try
        {
            List<ObjectsForDropDownSPPMRDto> lstObjectsForDropDownSPPMR = new List<ObjectsForDropDownSPPMRDto>();

            Guid RangesSellPriceId = Guid.Empty;
            if (Request.RangesSellPriceName != "")
            {
                List<clsBaseInfo> lstRangesSellPrice = _context.BaseInfos.Include(x => x.BaseInfoType)
                    .Where(x => x.BaseInfoType.Name.ToLower() == "rangessellprice").OrderBy(x => x.Order).ToList();

                bool blnCheckFindItem = false;
                foreach (var item in lstRangesSellPrice)
                {
                    if (blnCheckFindItem)
                    {
                        RangesSellPriceId = item.ID;
                        break;
                    }
                    if (item.Name.ToLower() == Request.RangesSellPriceName.ToLower())
                        blnCheckFindItem = true;
                }

                if (Request.RangesSellPriceName.ToLower()=="country" || Request.RangesSellPriceName.ToLower() == "province")
                {
                    lstObjectsForDropDownSPPMR = _context.ProvinceCities.Where(x => x.ParentId == Request.CoPrCiId)
                        .Select(item => new ObjectsForDropDownSPPMRDto
                        {
                            Id = item.ID,
                            ObjName = item.Name,
                        }).ToList();
                }
                else if (Request.RangesSellPriceName.ToLower() == "city")
                {
                    lstObjectsForDropDownSPPMR = _context.Areas.Where(x => x.ProvinceCityId == Request.CoPrCiId)
                        .Select(item => new ObjectsForDropDownSPPMRDto
                        {
                            Id = item.ID,
                            ObjName = item.Name,
                        }).ToList();
                }
                else if (Request.RangesSellPriceName.ToLower() == "area")
                {
                    lstObjectsForDropDownSPPMR = _context.Routes.Where(x => x.AreaId == Request.CoPrCiId)
                        .Select(item => new ObjectsForDropDownSPPMRDto
                        {
                            Id = item.ID,
                            ObjName = item.Name,
                        }).ToList();
                }
            }
            else
            {
                clsBaseInfo RangesSellPrice = _context.BaseInfos.Include(x => x.BaseInfoType)
                    .Where(x => x.BaseInfoType.Name.ToLower() == "rangessellprice" && x.Name.ToLower() == "country").FirstOrDefault();
                RangesSellPriceId = RangesSellPrice.ID;

                lstObjectsForDropDownSPPMR = _context.ProvinceCities.Where(x => x.ParentId == null)
                    .Select(item => new ObjectsForDropDownSPPMRDto
                    {
                        Id = item.ID,
                        ObjName = item.Name,
                    }).ToList();
            }


            string strMessage = "The list was returned correctly";
            return new ResultDto<ResultSellPriceForSPPMRWithParentRangeDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultSellPriceForSPPMRWithParentRangeDto()
                {
                    RangesSellPriceId = RangesSellPriceId,
                    lstObjects=lstObjectsForDropDownSPPMR,
                }
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while listing";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<ResultSellPriceForSPPMRWithParentRangeDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = null
            };
        }
    }
}