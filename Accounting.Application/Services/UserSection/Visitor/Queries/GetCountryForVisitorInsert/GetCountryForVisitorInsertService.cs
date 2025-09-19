using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetCountryForVisitorInsert;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetCountryForVisitorInsert;

public class GetCountryForVisitorInsertService: IGetCountryForVisitorInsertService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetCountryForVisitorInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultAllCountryForVisitorInsertDto>> GetCountryForVisitorInsert()
    {
        try
        {
            var AllCountry = _context.ProvinceCities
                .Where(x => x.ParentId == null)
                .Select(p => new ResultAllCountryForVisitorInsertDto()
                {
                    CountryId = p.ID,
                    Name = p.Name,
                    Priority = p.Priority,
                }).OrderBy(x => x.Priority).ToList();

            return new ResultDto<List<ResultAllCountryForVisitorInsertDto>>()
            {
                Data = AllCountry,
                IsSuccess = true,
                Message = "The list was returned correctly",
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

            return new ResultDto<List<ResultAllCountryForVisitorInsertDto>>()
            {
                Data = new List<ResultAllCountryForVisitorInsertDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}