using Accounting.Application.Interface.RouteSection.Area.Queries.ViewAreaDetails;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using System.Reflection;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Services.RouteSection.Area.Queries.ViewAreaDetails;

public class ViewAreaDetailsService: IViewAreaDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public ViewAreaDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultAreaForDetailsDto> ViewAreaDetails(RequestAreaForDetailsDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        try
        {
            var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
            var qryArea = _context.Areas.Where(x=>x.ID == Request.AreaId)
                .Select(p => new ResultAreaForDetailsDto()
                {
                    Name = p.AreaTranslates.FirstOrDefault(a => a.LanguageId == languageId) != null ?
                        p.AreaTranslates.FirstOrDefault(a => a.LanguageId == languageId).Name : p.Name,
                    Lang = p.Lang,
                    Lat = p.Lat,
                }).AsQueryable();
            if (qryArea.Count() != 0)
            {
                ResultAreaForDetailsDto ResultArea = qryArea.FirstOrDefault();
                return new ResultDto<ResultAreaForDetailsDto>()
                {
                    Data = ResultArea,
                    IsSuccess = true,
                    Message = "The record found",
                };
            }
            else
            {
                return new ResultDto<ResultAreaForDetailsDto>()
                {
                    Data = new ResultAreaForDetailsDto(),
                    IsSuccess = false,
                    Message = "The record was not found",
                };
            }
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while getting details";
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = strMessage
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<ResultAreaForDetailsDto>()
            {
                Data = new ResultAreaForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}