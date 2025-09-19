using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.SubProperty.Queries.GetAllSubProperty;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.SubProperty.Queries.GetAllSubProperty;

public class GetAllSubPropertyService: IGetAllSubPropertyService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllSubPropertyService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllSubPropertiesDto>> GetAllSubProperty(RequestGetAllSubPropertiesDto Request)
    {
        try
        {
            int rowsCount = 0;
            var qurGetAllSubProperty = _context.SubProperties.Select(x => new ResultGetAllSubPropertiesDto()
            {
                Id = x.ID,
                Name = x.Name,
                Description = x.Description,
            }).AsQueryable();

            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultGetAllSubPropertiesDto> lstAllProperties = new List<ResultGetAllSubPropertiesDto>();
            if (qurGetAllSubProperty != null)
            {
                //if (strParameter.Length == 0)
                //{
                //    lstAllProperties = lstAllProperties.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                //}
                //else 
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qurGetAllSubProperty = qurGetAllSubProperty.Where(x => x.Name.Contains(strSearchValue) || x.Description.Contains(strSearchValue));
                    lstAllProperties = qurGetAllSubProperty.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }
                else
                {
                    foreach (var item in strParameter)
                    {
                        switch (item.ToLower())
                        {
                            case "name":
                            {
                                qurGetAllSubProperty = qurGetAllSubProperty.Where(x => x.Name.Contains(strSearchValue));
                                break;
                            }
                            case "description":
                            {
                                qurGetAllSubProperty = qurGetAllSubProperty.Where(x => x.Description.Contains(strSearchValue));
                                break;
                            }
                            default:
                                break;
                        }
                    }
                    lstAllProperties = qurGetAllSubProperty.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }

                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllSubPropertiesDto>>()
                {
                    Data = lstAllProperties,
                    IsSuccess = true,
                    Message = strMessage,
                    ListCount = rowsCount
                };
            }
            else
            {
                string strMessage = "An error occurred while listing";
                return new ResultDto<List<ResultGetAllSubPropertiesDto>>()
                {
                    Data = new List<ResultGetAllSubPropertiesDto>(),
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
            return new ResultDto<List<ResultGetAllSubPropertiesDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllSubPropertiesDto>(),
                ListCount = 0
            };
        }
    }
}