using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetAllLanguageForCustomerInsert;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Customer.Queries.GetAllLanguageForCustomerInsert;

public class GetAllLanguageForCustomerInsertService: IGetAllLanguageForCustomerInsertService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllLanguageForCustomerInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllLanguageForCustomerDto>> GetAllLanguageForCustomerInsert()
    {
        try
        {
            List<ResultGetAllLanguageForCustomerDto> lstResultGetAllLanguageForComboDto =
                _context.BaseInfos.Include(x => x.BaseInfoType)
                    .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForCustomerDto
                    {
                        LanguageName = p.Name,
                        LanguageId = p.ID,
                    }).ToList();

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllLanguageForCustomerDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = lstResultGetAllLanguageForComboDto,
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
            return new ResultDto<List<ResultGetAllLanguageForCustomerDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllLanguageForCustomerDto>(),
            };
        }
    }
}