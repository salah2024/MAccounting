using Accounting.Application.Interface.RouteSection.Area.Queries.GetAllArea;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Services.RouteSection.Area.GetAllArea.Queries;

public class GetAllAreaService : IGetAllAreaService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllAreaService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllAreaDto>> GetAllArea(RequestGetAllAreaDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        try
        {
            var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
            int rowsCount = 0;
            var qryAllArea = _context.Areas.Select(p => new ResultGetAllAreaDto()
            {
                AreaId = p.ID,
                AreaName = p.AreaTranslates.FirstOrDefault(a=>a.LanguageId==languageId)!=null?
                p.AreaTranslates.FirstOrDefault(a=>a.LanguageId==languageId).Name:p.Name,
                Lang = p.Lang,
                Lat = p.Lat,
                CityId = p.ProvinceCityId,
                Order = p.Order,
                IsDelete = p.IsDeleted
            }).Where(x => x.CityId == Request.ProvinceCityId).AsEnumerable();
            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultGetAllAreaDto> lstAllAreas = new List<ResultGetAllAreaDto>();
            if (qryAllArea != null)
            {
                //if (strParameter.Length == 0)
                //{
                //    lstAllAreas = qryAllArea.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                //}
                //else 
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qryAllArea = qryAllArea.Where(x => x.AreaName.Contains(strSearchValue));
                    lstAllAreas = qryAllArea.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }
                else
                {
                    foreach (var item in strParameter)
                    {
                        switch (item.ToLower())
                        {
                            case "name":
                            {
                                qryAllArea = qryAllArea.Where(x => x.AreaName.Contains(strSearchValue));
                                break;
                            }
                            default:
                                break;
                        }
                    }
                    lstAllAreas = qryAllArea.ToPaged(Request.Page, Request.PageSize, out rowsCount).OrderBy(x => x.Order).ToList();
                }

                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllAreaDto>>()
                {
                    Data = lstAllAreas,
                    IsSuccess = true,
                    Message = strMessage,
                    ListCount=rowsCount
                };
            }
            else
            {
                string strMessage = "An error occurred while listing";
                return new ResultDto<List<ResultGetAllAreaDto>>()
                {
                    Data = new List<ResultGetAllAreaDto>(),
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
                ApplicationName="Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<List<ResultGetAllAreaDto>>()
            {
                Data = new List<ResultGetAllAreaDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}