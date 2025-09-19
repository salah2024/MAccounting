using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllCountryProvinceCityForCombo;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using System.Reflection;
using Accounting.Common.Generate.Token;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllCountryProvinceCityForCombo;

public class GetAllCountryProvinceCityForComboService: IGetAllCountryProvinceCityForComboService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllCountryProvinceCityForComboService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultAllCountryProvinceCityForComboDto>> GetAllCountryOrProvinceForCombo(RequestAllCountryProvinceCityForComboDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        try
        {
            var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
            int rowsCount = 0;
            List<ResultAllCountryProvinceCityForComboDto> lstResultAllProvinceCity = 
                _context.ProvinceCities.Where(x => x.ParentId == Request.ProvinceCityId)
                    .Select(x => new ResultAllCountryProvinceCityForComboDto
                    {
                        ProvinceCityId = x.ID,
                        ProvinceCityName = x.ProvinceCityTranslates.FirstOrDefault(p=>p.LanguageId == languageId)!=null?
                            x.ProvinceCityTranslates.FirstOrDefault(p=>p.LanguageId == languageId).Name:x.Name,
                        Description = x.Des,
                        Priority=x.Priority,
                    }).OrderBy(x=>x.Priority).ToList();

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultAllCountryProvinceCityForComboDto>>()
            {
                IsSuccess = true,
                Data = lstResultAllProvinceCity,
                Message = strMessage,
                ListCount = rowsCount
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

            return new ResultDto<List<ResultAllCountryProvinceCityForComboDto>>()
            {
                IsSuccess = false,
                Data = new List<ResultAllCountryProvinceCityForComboDto>(),
                Message = strMessage,
                ListCount =0
            };
        }
    }
}