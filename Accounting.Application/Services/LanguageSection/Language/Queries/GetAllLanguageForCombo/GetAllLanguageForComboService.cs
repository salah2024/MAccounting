using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguageForCombo;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguageForCombo;

public class GetAllLanguageForComboService: IGetAllLanguageForComboService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllLanguageForComboService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllLanguageForComboDto>> GetAllLanguageForCombo()
    {
        try
        {
            List<ResultGetAllLanguageForComboDto> lstResultGetAllLanguageForComboDto =
                _context.BaseInfos.Include(x => x.BaseInfoType)
                    .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForComboDto
                    {
                        LanguageName = p.Name,
                        LanguageId = p.ID,
                    }).ToList();

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllLanguageForComboDto>>()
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

            return new ResultDto<List<ResultGetAllLanguageForComboDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllLanguageForComboDto>(),
            };
        }
    }
}