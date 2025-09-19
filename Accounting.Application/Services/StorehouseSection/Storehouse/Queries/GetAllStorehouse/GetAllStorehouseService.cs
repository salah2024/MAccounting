using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetAllStorehouse;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetAllStorehouse;

public class GetAllStorehouseService: IGetAllStorehouseService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllStorehouseService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public string GetRouteName(Guid RouteId)
    {
        var routeName = _context.Routes.FirstOrDefault(x=>x.ID==RouteId).Name;
        return routeName;
    }
    public ResultDto<List<ResultGetAllStorehouseDto>> GetAllStorehouse(RequestGetAllStorehouseDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        try
        {
            int rowsCount = 0;
            //var qryAllStorehouse1 = _context.Storehouses.Include(x => x.StorehouseAddress).ThenInclude(x => x.Route)
            //                        .ThenInclude(x => x.Area).ThenInclude(x => x.ProvinceCity).Where(x => x.ParentId == null)
            //    .Select(p => new ResultGetAllStorehouseDto()
            //    {
            //        Id = p.ID,
            //        Code = p.Code,
            //        Name = p.Name,
            //        Description = p.Description,
            //        Address = p.StorehouseAddress.Address + " - " + p.StorehouseAddress.Route.Name + " - " +
            //                  p.StorehouseAddress.Route.Area.Name + " - " + p.StorehouseAddress.Route.Area.ProvinceCity.Name + " - " +
            //                  _context.ProvinceCitys.FirstOrDefault(xx => xx.ID == p.StorehouseAddress.Route.Area.ProvinceCity.ParentId).Name,
            //        Lang = p.StorehouseAddress.Lang,
            //        Lat = p.StorehouseAddress.Lat,
            //        Tel = p.StorehouseAddress.Tel,
            //        PostalCode = p.StorehouseAddress.PostalCode
            //    }).ToList();
            Guid LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
            var qryAllStorehouse = _context.Storehouses.Where(x=>x.ParentId==null)
                .Select(p => new ResultGetAllStorehouseDto()
                {
                    Id = p.ID,
                    Code = p.Code,
                    Name = p.StorehouseTranslates.FirstOrDefault(x=>x.LanguageId == LanguageId)!=null?
                        p.StorehouseTranslates.FirstOrDefault(x=>x.LanguageId == LanguageId).Name:p.Name,
                    Description = p.StorehouseTranslates.FirstOrDefault(x => x.LanguageId == LanguageId) != null ?
                        p.StorehouseTranslates.FirstOrDefault(x => x.LanguageId == LanguageId).Description : p.Description,
                    Address = _context.ProvinceCities.Where(xx => xx.ID ==
                                                                 p.StorehouseAddress.Route.Area.ProvinceCity.ParentId).FirstOrDefault() == null ? "" :
                        _context.ProvinceCities.FirstOrDefault(xx => xx.ID == p.StorehouseAddress.Route.Area.ProvinceCity.ParentId).Name + " - " +
                        p.StorehouseAddress.Route.Area.ProvinceCity.Name + " - " + p.StorehouseAddress.Route.Area.Name
                        + " - " + p.StorehouseAddress.Route.Name + " - " + p.StorehouseAddress.Address,
                    Lang = p.StorehouseAddress == null ? 0 : p.StorehouseAddress.Lang,
                    Lat = p.StorehouseAddress == null ? 0 : p.StorehouseAddress.Lat,
                    Tel = p.StorehouseAddress == null ? "" : p.StorehouseAddress.Tel,
                    PostalCode = p.StorehouseAddress == null ? "" : p.StorehouseAddress.PostalCode
                }).AsQueryable();
            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultGetAllStorehouseDto> lstAllStorehousees = new List<ResultGetAllStorehouseDto>();
            if (qryAllStorehouse != null)
            {
                //if (strParameter.Length == 0)
                //{
                //    lstAllStorehousees = lstAllStorehousees.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                //}
                //else 
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qryAllStorehouse = qryAllStorehouse.Where(x => x.Name.Contains(strSearchValue) ||
                                                                   x.Code.Contains(strSearchValue) || x.Tel.Contains(strSearchValue) || x.PostalCode.Contains(strSearchValue) ||
                                                                   x.Description.Contains(strSearchValue));
                    lstAllStorehousees = qryAllStorehouse.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }
                else
                {
                    foreach (var item in strParameter)
                    {
                        switch (item.ToLower())
                        {
                            case "name":
                            {
                                qryAllStorehouse = qryAllStorehouse.Where(x => x.Name.Contains(strSearchValue));
                                break;
                            }
                            case "code":
                            {
                                qryAllStorehouse = qryAllStorehouse.Where(x => x.Code.Contains(strSearchValue));
                                break;
                            }
                            case "description":
                            {
                                qryAllStorehouse = qryAllStorehouse.Where(x => x.Description.Contains(strSearchValue));
                                break;
                            }
                            case "tel":
                            {
                                qryAllStorehouse = qryAllStorehouse.Where(x => x.Tel.Contains(strSearchValue));
                                break;
                            }
                            case "postalcode":
                            {
                                qryAllStorehouse = qryAllStorehouse.Where(x => x.PostalCode.Contains(strSearchValue));
                                break;
                            }
                            default:
                                break;
                        }
                    }
                    lstAllStorehousees = qryAllStorehouse.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }

                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllStorehouseDto>>()
                {
                    Data = lstAllStorehousees,
                    IsSuccess = true,
                    Message = strMessage,
                    ListCount = rowsCount
                };
            }
            else
            {
                string strMessage = "An error occurred while listing";
                return new ResultDto<List<ResultGetAllStorehouseDto>>()
                {
                    Data = new List<ResultGetAllStorehouseDto>(),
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

            return new ResultDto<List<ResultGetAllStorehouseDto>>()
            {
                IsSuccess = false,
                Message = strMessage,//خطا در لیست گیری صورت گرفت
                Data = new List<ResultGetAllStorehouseDto>()
            };
        }
    }
}