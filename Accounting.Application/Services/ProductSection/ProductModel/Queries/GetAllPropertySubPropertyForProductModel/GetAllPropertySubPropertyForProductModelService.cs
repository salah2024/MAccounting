using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllPropertySubPropertyForProductModel;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllPropertySubPropertyForProductModel;

public class GetAllPropertySubPropertyForProductModelService: IGetAllPropertySubPropertyForProductModelService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllPropertySubPropertyForProductModelService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllPropertySubPropertyForProductModelDto>>
        GetAllPropertySubPropertyForProductModel(RequestGetAllPropertySubPropertyForProductModelDto Request)
    {
        try
        {
            List<AllPropertySubPropertyForProductModelDto> AllPropertySubProperty = _context.ProductModelPropertySubProperties
                .Where(x => x.ProductModelId == Request.ProductModelId).Select(x => new AllPropertySubPropertyForProductModelDto()
                {
                    PropertyId = x.PropertySubProperty.PropertyId,
                    SubPropertyId = x.PropertySubProperty.SubPropertyId,
                    SubPropertyName=x.PropertySubProperty.SubProperty.Name
                }).ToList();

            List<Guid> lstPropertyId = new List<Guid>();
            foreach (var item in AllPropertySubProperty)
            {
                if (!lstPropertyId.Contains(item.PropertyId))
                    lstPropertyId.Add(item.PropertyId);
            }

            List<ResultGetAllPropertySubPropertyForProductModelDto> lstGetAllPropertySubProperty =
                new List<ResultGetAllPropertySubPropertyForProductModelDto>();

            foreach (var item in lstPropertyId)
            {
                List<GetAllSubPropertyForProductModelDto> lstSubPropertyId = new List<GetAllSubPropertyForProductModelDto>();
                foreach (var ProSubPro in AllPropertySubProperty)
                {
                    if (item == ProSubPro.PropertyId)
                    {
                        lstSubPropertyId.Add(new GetAllSubPropertyForProductModelDto
                        {
                            SubPropertyId=ProSubPro.SubPropertyId,
                            SubPropertyName=ProSubPro.SubPropertyName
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
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllPropertySubPropertyForProductModelDto>(),
                ListCount = 0
            };
        }
    }
}