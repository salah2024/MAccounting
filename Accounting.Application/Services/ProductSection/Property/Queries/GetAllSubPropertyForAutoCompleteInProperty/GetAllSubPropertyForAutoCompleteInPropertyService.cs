using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetAllSubPropertyForAutoCompleteInProperty;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Property.Queries.GetAllSubPropertyForAutoCompleteInProperty;

public class GetAllSubPropertyForAutoCompleteInPropertyService: IGetAllSubPropertyForAutoCompleteInPropertyService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllSubPropertyForAutoCompleteInPropertyService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllSubPropertyForAutoCompleteInPropertyDto>> GetAllSubPropertyForAutoCompleteInProperty(RequestGetAllSubPropertyForAutoCompleteInPropertyDto request)
    {
        try
        {
            int rowsCount = 0;
            if (request.SubPropertyNameForSearch.Length > 3)
            {
                var qurGetAllSubProperty = _context.SubProperties.Where(x => x.Name.Contains(request.SubPropertyNameForSearch)).Select(x => new ResultGetAllSubPropertyForAutoCompleteInPropertyDto()
                {
                    Id = x.ID,
                    Name = x.Name,
                    Description=x.Description,
                }).ToList();
                if (qurGetAllSubProperty.Count() > 0)
                {
                    var result = qurGetAllSubProperty.ToList();
                    return new ResultDto<List<ResultGetAllSubPropertyForAutoCompleteInPropertyDto>>()
                    {
                        IsSuccess = true,
                        Message = "The list was returned correctly",
                        Data = result,
                        ListCount = rowsCount
                    };
                }
                else
                {
                    return new ResultDto<List<ResultGetAllSubPropertyForAutoCompleteInPropertyDto>>()
                    {
                        IsSuccess = true,
                        Message = "The list is empty",
                        Data = new List<ResultGetAllSubPropertyForAutoCompleteInPropertyDto>(),
                        ListCount = rowsCount
                    };
                }
            }
            else
            {
                return new ResultDto<List<ResultGetAllSubPropertyForAutoCompleteInPropertyDto>>()
                {
                    IsSuccess = false,
                    Message = "The length of the sent parameter for search is less than 3 characters",//طول پارامتر ارسالی برای جستجو زیر 3 کاراکتر است
                    Data = new List<ResultGetAllSubPropertyForAutoCompleteInPropertyDto>(),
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
            return new ResultDto<List<ResultGetAllSubPropertyForAutoCompleteInPropertyDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllSubPropertyForAutoCompleteInPropertyDto>(),
                ListCount = 0
            };
        }
    }
}