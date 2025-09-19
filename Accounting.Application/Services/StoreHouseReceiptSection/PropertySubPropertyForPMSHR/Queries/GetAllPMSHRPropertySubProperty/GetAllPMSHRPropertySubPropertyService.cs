using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Queries.GetAllPMSHRPropertySubProperty;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllPropertySubPropertyForProductModel;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Queries.GetAllPMSHRPropertySubProperty;



public class GetAllPMSHRPropertySubPropertyService: IGetAllPMSHRPropertySubPropertyService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllPMSHRPropertySubPropertyService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllPropertySubPropertyForProductModelDto>> GetAllPMSHRPropertySubProperty(RequestGetAllPMSHRPropertySubPropertyDto Request)
    {
        try
        {
            List<ResultGetAllPMSHRPropertySubPropertyDto> lstAllPMSHRPropertySubProperty =
                _context.ProductModelStoreHouseReceiptPropertySubProperties
                    .Where(x => x.ProductModelStoreHouseReceiptId == Request.ProductModelStoreHouseReceiptId)
                    .Select(item => new ResultGetAllPMSHRPropertySubPropertyDto
                    {
                        PropertySubPropertyForPMSHRId = item.ID,
                        PropertyName = item.PropertySubProperty.Property.Name,
                        SubPropertyName = item.PropertySubProperty.SubProperty.Name,
                        PropertyId = item.PropertySubProperty.PropertyId,
                        SubPropertyId = item.PropertySubProperty.SubPropertyId,
                    }).ToList();

            List<Guid> lstPropertyId = new List<Guid>();
            foreach (var item in lstAllPMSHRPropertySubProperty)
            {
                if (!lstPropertyId.Contains(item.PropertyId))
                    lstPropertyId.Add(item.PropertyId);
            }

            List<ResultGetAllPropertySubPropertyForProductModelDto> lstGetAllPropertySubProperty =
                new List<ResultGetAllPropertySubPropertyForProductModelDto>();

            foreach (var item in lstPropertyId)
            {
                List<GetAllSubPropertyForProductModelDto> lstSubPropertyId = new List<GetAllSubPropertyForProductModelDto>();
                foreach (var ProSubPro in lstAllPMSHRPropertySubProperty)
                {
                    if (item == ProSubPro.PropertyId)
                    {
                        lstSubPropertyId.Add(new GetAllSubPropertyForProductModelDto
                        {
                            SubPropertyId = ProSubPro.SubPropertyId,
                            SubPropertyName = ProSubPro.SubPropertyName
                        });
                    }
                }
                ResultGetAllPropertySubPropertyForProductModelDto PropertySubPropertyForProductModel
                    = new ResultGetAllPropertySubPropertyForProductModelDto
                    {
                        PropertyId = item,
                        lstSubPropertyIds = lstSubPropertyId
                    };
                lstGetAllPropertySubProperty.Add(PropertySubPropertyForProductModel);
            }
            return new ResultDto<List<ResultGetAllPropertySubPropertyForProductModelDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = lstGetAllPropertySubProperty,
                ListCount = lstGetAllPropertySubProperty.Count
            };

            //List<ResultGetAllPMSHRPropertySubPropertyDto> lstAllPMSHRPropertySubProperty = 
            //    _context.ProductModelStoreHouseReceiptPropertySubProperties
            //    .Where(x => x.ProductModelStoreHouseReceiptId == Request.ProductModelStoreHouseReceiptId)
            //    .Select(item=>new ResultGetAllPMSHRPropertySubPropertyDto
            //    {
            //        PropertySubPropertyForPMSHRId=item.ID,
            //        PropertyName = item.PropertySubProperty.Property.Name,
            //        SubPropertyName = item.PropertySubProperty.SubProperty.Name
            //    }).ToList();
            //string strMessage = "The list was returned correctly";
            //return new ResultDto<List<ResultGetAllPMSHRPropertySubPropertyDto>>()
            //{
            //    Data = lstAllPMSHRPropertySubProperty,
            //    IsSuccess = true,
            //    Message = strMessage,
            //    ListCount = lstAllPMSHRPropertySubProperty.Count
            //};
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

            return new ResultDto<List<ResultGetAllPropertySubPropertyForProductModelDto>>()
            {
                IsSuccess = false,
                Message = strMessage,//خطا در لیست گیری صورت گرفت
                Data = null
            };
        }
    }
}