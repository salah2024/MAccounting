using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetAllPropertyWithSubProperties;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Property.Queries.GetAllPropertyWithSubProperties;

public class GetAllPropertyWithSubPropertiesService: IGetAllPropertyWithSubPropertiesService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllPropertyWithSubPropertiesService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllPropertyWithSubPropertiesDto>> GetAllPropertyWithSubProperties(RequestGetAllPropertyWithSubPropertiesDto Request)
    {
        try
        {
            int rowsCount = 0;
            var qurGetAllProperty = _context.Properties.Select(x => new ResultGetAllPropertyWithSubPropertiesDto()
            {
                PropertyId = x.ID,
                PropertyName = x.Name,
                PropertyDescription=x.Description,
                lstSubProperties = _context.PropertySubProperties.Where(xx => xx.PropertyId == x.ID).Select(xx => new SubPropertyForGetAllPropertyWithSubPropertiesDto
                {
                    SubPropertyId = xx.SubProperty.ID,
                    SubPropertyName = xx.SubProperty.Name,
                    SubPropertyDescription=xx.SubProperty.Description,
                }).ToList(),
            }).AsQueryable();

            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultGetAllPropertyWithSubPropertiesDto> lstAllProperties = new List<ResultGetAllPropertyWithSubPropertiesDto>();
            if (qurGetAllProperty != null)
            {
                //if (strParameter.Length == 0)
                //{
                //    lstAllProperties = lstAllProperties.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                //}
                //else 
                if (strParameter.Contains("All") || strParameter[0]=="")
                {
                    qurGetAllProperty = qurGetAllProperty.Where(x => x.PropertyName.Contains(strSearchValue) || x.PropertyDescription.Contains(strSearchValue));
                    lstAllProperties = qurGetAllProperty.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }
                else
                {
                    foreach (var item in strParameter)
                    {
                        switch (item.ToLower())
                        {
                            case "propertyname":
                            {
                                qurGetAllProperty = qurGetAllProperty.Where(x => x.PropertyName.Contains(strSearchValue));
                                break;
                            }
                            case "propertydescription":
                            {
                                qurGetAllProperty = qurGetAllProperty.Where(x => x.PropertyDescription.Contains(strSearchValue));
                                break;
                            }
                            default:
                                break;
                        }
                    }
                    lstAllProperties = qurGetAllProperty.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }

                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllPropertyWithSubPropertiesDto>>()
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
                return new ResultDto<List<ResultGetAllPropertyWithSubPropertiesDto>>()
                {
                    Data = new List<ResultGetAllPropertyWithSubPropertiesDto>(),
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
            return new ResultDto<List<ResultGetAllPropertyWithSubPropertiesDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllPropertyWithSubPropertiesDto>(),
                ListCount = 0
            };
        }
    }
}