using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllProvinceCity;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllProvinceCity;

public class GetAllProvinceCityService : IGetAllProvinceCityService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllProvinceCityService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultAllProvinceCityDto>> GetAllProvinceCity(RequestAllProvinceCityDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        try
        {
            var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
            int rowsCount = 0;
            var qryAllProvinceCity = _context.ProvinceCities
                .Where(x=>x.ParentId == Request.ProvinceCityId)
                .Select(p => new ResultAllProvinceCityDto()
                {
                    ProvinceCityId = p.ID,
                    ParentId = p.ParentId,
                    Name =  p.ProvinceCityTranslates.FirstOrDefault(p => p.LanguageId == languageId) != null ?
                        p.ProvinceCityTranslates.FirstOrDefault(p => p.LanguageId == languageId).Name : p.Name,
                    Des = p.Des,
                    Priority = p.Priority,
                }).OrderBy(x => x.Priority).AsQueryable();
            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultAllProvinceCityDto> lstAllProvinceCitys = new List<ResultAllProvinceCityDto>();
            if (qryAllProvinceCity != null)
            {
                //if (strParameter.Length == 0)
                //{
                //    lstAllProvinceCitys = qryAllProvinceCity.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                //}
                //else 
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qryAllProvinceCity = qryAllProvinceCity.Where(x => x.Name.Contains(strSearchValue) || x.Des.Contains(strSearchValue));
                    lstAllProvinceCitys = qryAllProvinceCity.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }
                else
                {
                    foreach (var item in strParameter)
                    {
                        switch (item.ToLower())
                        {
                            case "name":
                            {
                                qryAllProvinceCity = qryAllProvinceCity.Where(x => x.Name.Contains(strSearchValue));
                                break;
                            }
                            case "description":
                            {
                                qryAllProvinceCity = qryAllProvinceCity.Where(x => x.Des.Contains(strSearchValue));
                                break;
                            }
                            default:
                                break;
                        }
                    }
                    lstAllProvinceCitys = qryAllProvinceCity.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }

                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultAllProvinceCityDto>>()
                {
                    Data = lstAllProvinceCitys,
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "An error occurred while listing";
                return new ResultDto<List<ResultAllProvinceCityDto>>()
                {
                    Data = new List<ResultAllProvinceCityDto>(),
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

            return new ResultDto<List<ResultAllProvinceCityDto>>()
            {
                Data = new List<ResultAllProvinceCityDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}