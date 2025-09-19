using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.PropertySubProperty.Queries.GetAllPropertySubProperty;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.PropertySubProperty.Queries.GetAllPropertySubProperty;

public class GetAllPropertySubPropertyService: IGetAllPropertySubPropertyService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllPropertySubPropertyService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllPropertySubPropertyDto>> GetAllPropertySubProperty()
    {
        try
        {
            int rowsCount = 0;
            var qurGetAllPropertySubProperty = _context.PropertySubProperties.Select(x => new ResultGetAllPropertySubPropertyDto()
            {
                PropertyId=x.PropertyId,
                PropertyName=x.Property.Name,
                lstSubProperty= _context.SubProperties.Where(xx=>xx.ID==x.SubPropertyId).Select(xx=>new resultSubPropertyDto
                {
                    SubPropertyId=xx.ID,
                    SubPropertyName=xx.Name
                }).ToList(),
            }).ToList();
            if (qurGetAllPropertySubProperty.Count() > 0)
            {
                var result = qurGetAllPropertySubProperty.ToList();
                return new ResultDto<List<ResultGetAllPropertySubPropertyDto>>()
                {
                    IsSuccess = true,
                    Message = "The list was returned correctly",
                    Data = result,
                    ListCount = qurGetAllPropertySubProperty.Count()
                };
            }
            else
            {
                return new ResultDto<List<ResultGetAllPropertySubPropertyDto>>()
                {
                    IsSuccess = true,
                    Message = "The list is empty",
                    Data = new List<ResultGetAllPropertySubPropertyDto>(),
                    ListCount = rowsCount
                };
            }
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
            return new ResultDto<List<ResultGetAllPropertySubPropertyDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllPropertySubPropertyDto>(),
                ListCount = 0
            };
        }
    }
}