using Accounting.Application.Interface.RouteSection.Area.Queries.GetAllAreaForCombo;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Services.RouteSection.Area.Queries.GetAllAreaForCombo;

public class GetAllAreaForComboService : IGetAllAreaForComboService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllAreaForComboService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllAreaForComboDto>> GetAllAreaForCombo(RequestGetAllAreaForComboDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        try
        {
            var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
            var qryAllAreaForCombo = _context.Areas.OrderBy(x=>x.Order).Select(p => new ResultGetAllAreaForComboDto()
            {
                AreaId = p.ID,
                AreaName = p.AreaTranslates.FirstOrDefault(a => a.LanguageId == languageId) != null ?
                    p.AreaTranslates.FirstOrDefault(a => a.LanguageId == languageId).Name : p.Name,
                CityId = p.ProvinceCityId,
            }).Where(x => x.CityId == Request.ProvinceCityId).AsQueryable();
            if (qryAllAreaForCombo != null)
            {
                List<ResultGetAllAreaForComboDto> lstAllAreasForCombo = qryAllAreaForCombo.ToList();
                   
                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllAreaForComboDto>>()
                {
                    Data = lstAllAreasForCombo,
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                return new ResultDto<List<ResultGetAllAreaForComboDto>>()
                {
                    Data = new List<ResultGetAllAreaForComboDto>(),
                    IsSuccess = false,
                    Message = "An error occurred while listing",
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
                logLevel=LogLevel.Error,
                ApplicationName= "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<List<ResultGetAllAreaForComboDto>>()
            {
                Data = new List<ResultGetAllAreaForComboDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}