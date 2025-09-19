using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Queries.GetPropertySubPropertyForPMSHR;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetPropertySubPropertyForPMSHR;



public class GetPropertySubPropertyForPMSHRService : IGetPropertySubPropertyForPMSHRService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetPropertySubPropertyForPMSHRService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllPropertySubPropertyForPMSHRDto>> GetPropertySubPropertyForPMSHR(RequestGetAllPropertySubPropertyForPMSHRDto Request)
    {
        try
        {
            List<GetAllPropertySubPropertySeparateDto> PropertySubProperties = _context.ProductModelPropertySubProperties.Where(x => x.ProductModelId == Request.ProductModelId)
                .Select(p => new GetAllPropertySubPropertySeparateDto()
                {
                    PropertyId = p.PropertySubProperty.PropertyId,
                    PropertyName=p.PropertySubProperty.Property.Name,
                    SubPropertyId = p.PropertySubProperty.SubPropertyId,
                    SubPropertyName=p.PropertySubProperty.SubProperty.Name
                }).ToList();

            List<ResultGetAllPropertySubPropertyForPMSHRDto> lstPropertySubPropertyForPMSHR = new List<ResultGetAllPropertySubPropertyForPMSHRDto>();
            foreach (var item in PropertySubProperties)
            {
                bool blnCheckPropertyIdIsExistInList = false;
                foreach (var item1 in lstPropertySubPropertyForPMSHR)
                {
                    if (item.PropertyId == item1.PropertyId)
                    {
                        blnCheckPropertyIdIsExistInList = true;
                        break;
                    }
                }
                if (!blnCheckPropertyIdIsExistInList)
                {
                    List<SubPropertiesDto> lstSubProperties = new List<SubPropertiesDto>();
                    foreach (var item2 in PropertySubProperties)
                    {
                        if (item.PropertyId == item2.PropertyId)
                        {
                            SubPropertiesDto subProperty = new SubPropertiesDto
                            {
                                SubPropertyId = item2.SubPropertyId,
                                SubPropertyName=item2.SubPropertyName,
                            };
                            lstSubProperties.Add(subProperty);
                        }
                    }
                    ResultGetAllPropertySubPropertyForPMSHRDto PropertySubPropertyForPMSHRDto = new ResultGetAllPropertySubPropertyForPMSHRDto
                    {
                        PropertyId = item.PropertyId,
                        PropertyName=item.PropertyName,
                        lstSubProperty=lstSubProperties
                    };
                    lstPropertySubPropertyForPMSHR.Add(PropertySubPropertyForPMSHRDto);
                }
            }

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllPropertySubPropertyForPMSHRDto>>()
            {
                Data = lstPropertySubPropertyForPMSHR,
                IsSuccess = true,
                Message = strMessage,
                ListCount = lstPropertySubPropertyForPMSHR.Count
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

            return new ResultDto<List<ResultGetAllPropertySubPropertyForPMSHRDto>>()
            {
                IsSuccess = false,
                Message = strMessage,//خطا در لیست گیری صورت گرفت
                Data = null
            };
        }
    }
}