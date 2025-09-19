using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.BaseInfoSection.DefaultValue.Queries.GetAllDefaultValues;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetAllDefaultValues;

public class GetAllDefaultValuesService: IGetAllDefaultValuesService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllDefaultValuesService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllDefaultValueDto>> GetAllDefaultValue(RequestGetAllDefaultValueDto Request)
    {
        try
        {
            int rowsCount = 0;
            var qryAllDefaultValue = _context.DefaultValueses.Select(p => new ResultGetAllDefaultValueDto()
            {
                DefaultValueId=p.ID,
                Key = p.Key,
                Value = p.Value,
                RelatedTo = p.RelatedTo,
                BaseInfoName = p.BaseInfo.Name
            }).AsQueryable();
            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultGetAllDefaultValueDto> lstAllDefaultValuees = new List<ResultGetAllDefaultValueDto>();
            if (qryAllDefaultValue != null)
            {
                //if (strParameter.Length == 0)
                //{
                //    lstAllDefaultValuees = lstAllDefaultValuees.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                //}
                //else 
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qryAllDefaultValue = qryAllDefaultValue.Where(x => x.Key.Contains(strSearchValue) || x.Value.Contains(strSearchValue)
                        || x.RelatedTo.Contains(strSearchValue));
                    lstAllDefaultValuees = qryAllDefaultValue.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }
                else
                {
                    foreach (var item in strParameter)
                    {
                        switch (item.ToLower())
                        {
                            case "key":
                            {
                                qryAllDefaultValue = qryAllDefaultValue.Where(x => x.Key.Contains(strSearchValue));
                                break;
                            }
                            case "value":
                            {
                                qryAllDefaultValue = qryAllDefaultValue.Where(x => x.Value.Contains(strSearchValue));
                                break;
                            }
                            case "relatedto":
                            {
                                qryAllDefaultValue = qryAllDefaultValue.Where(x => x.RelatedTo.Contains(strSearchValue));
                                break;
                            }
                            default:
                                break;
                        }
                    }
                    lstAllDefaultValuees = qryAllDefaultValue.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }

                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllDefaultValueDto>>()
                {
                    Data = lstAllDefaultValuees,
                    IsSuccess = true,
                    Message = strMessage,
                    ListCount = rowsCount
                };
            }
            else
            {
                string strMessage = "An error occurred while listing";
                return new ResultDto<List<ResultGetAllDefaultValueDto>>()
                {
                    Data = new List<ResultGetAllDefaultValueDto>(),
                    IsSuccess = false,
                    Message = strMessage,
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

            return new ResultDto<List<ResultGetAllDefaultValueDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllDefaultValueDto>()
            };
        }
    }
}