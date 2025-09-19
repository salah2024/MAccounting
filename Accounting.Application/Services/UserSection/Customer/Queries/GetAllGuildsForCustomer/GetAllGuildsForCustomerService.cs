using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetAllGuildsForCustomer;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Customer.Queries.GetAllGuildsForCustomer;

public class GetAllGuildsForCustomerService: IGetAllGuildsForCustomerService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllGuildsForCustomerService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultAllGuildsForCustomerDto>> GetAllGuildsForCustomer(ResultGetTokenDto reqFrm)
    {
        try
        {
            var languageId = Guid.Parse(reqFrm.LanguageId);
            int rowsCount = 0;
            var qryAllRole = _context.Guilds.Select(p => new ResultAllGuildsForCustomerDto()
            {
                Id = p.ID,
                Name = p.GuildsTranslates.FirstOrDefault(g=>g.LanguageId == languageId)!= null ?
                    p.GuildsTranslates.FirstOrDefault(g=>g.LanguageId == languageId).Name:p.Name,
            }).AsQueryable();
            List<ResultAllGuildsForCustomerDto> lstAllGuilds = new List<ResultAllGuildsForCustomerDto>();
            string strMessage = "The list was returned correctly";
            lstAllGuilds = qryAllRole.ToList();
            return new ResultDto<List<ResultAllGuildsForCustomerDto>>()
            {
                Data = lstAllGuilds,
                IsSuccess = true,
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

            return new ResultDto<List<ResultAllGuildsForCustomerDto>>()
            {
                Data = new List<ResultAllGuildsForCustomerDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}