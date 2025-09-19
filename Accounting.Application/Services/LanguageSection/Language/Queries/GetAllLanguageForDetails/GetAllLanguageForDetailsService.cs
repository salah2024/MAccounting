using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguageForDetails;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguageForDetails;

public class GetAllLanguageForDetailsService: IGetAllLanguageForDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllLanguageForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllLanguageForDetailsDto>> GetAllLanguageForDetails(RequestGetAllLanguageForDetailsDto request)
    {
        try
        {
            List<ResultGetAllLanguageForDetailsDto> lstResultGetAllLanguageDto =
                _context.BaseInfos.Include(x => x.BaseInfoType)
                    .Where(x => x.BaseInfoType.Name.ToLower() == "language" && x.ID == request.LanguageId)
                    .Select(p => new ResultGetAllLanguageForDetailsDto
                    {
                        Description = p.Description,
                        LanguageName = p.Name,
                    }).ToList();
            if (lstResultGetAllLanguageDto.Count > 0)
            {
                string strMessage = "The record found";
                return new ResultDto<List<ResultGetAllLanguageForDetailsDto>>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = lstResultGetAllLanguageDto,
                };
            }
            else
            {
                string strMessage = "The record not found";
                return new ResultDto<List<ResultGetAllLanguageForDetailsDto>>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new List<ResultGetAllLanguageForDetailsDto>(),
                };
            }

        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while getting Details";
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

            return new ResultDto<List<ResultGetAllLanguageForDetailsDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllLanguageForDetailsDto>(),
            };
        }
    }
}