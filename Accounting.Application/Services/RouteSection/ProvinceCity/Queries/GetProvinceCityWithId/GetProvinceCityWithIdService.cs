using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetProvinceCityWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetProvinceCityWithId;

public class GetProvinceCityWithIdService: IGetProvinceCityWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetProvinceCityWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultProvinceCityDto> GetProvinceCityWithId(RequestProvinceCityDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        try
        {
            var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
            var qryProvinceCity = _context.ProvinceCities.Where(x=>x.ID == Request.ProvinceCityId)
                .Select(p => new ResultProvinceCityDto()
                {
                    Name = p.Name,
                    Des = p.Des,
                }).AsQueryable();
            if (qryProvinceCity.Count() != 0)
            {
                string strMessage = "The record found";
                ResultProvinceCityDto ResultProvinceCity = qryProvinceCity.FirstOrDefault();
                return new ResultDto<ResultProvinceCityDto>()
                {
                    Data = ResultProvinceCity,
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultProvinceCityDto>()
                {
                    Data = new ResultProvinceCityDto(),
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while getting record info";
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

            return new ResultDto<ResultProvinceCityDto>()
            {
                Data = new ResultProvinceCityDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}