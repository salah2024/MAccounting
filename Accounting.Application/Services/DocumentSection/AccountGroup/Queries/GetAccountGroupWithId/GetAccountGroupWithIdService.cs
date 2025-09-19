using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetAccountGroupWithIdService;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAccountGroupWithId;

public class GetAccountGroupWithIdService : IGetAccountGroupWithIdService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAccountGroupWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultAccountGroupWithIdDto> GetAccountGroupWithId(RequestAccountGroupWithIdDto request)
    {
        try
        {
            var qryAccountGroup =
                _context.AccountingHeads.Where(a => a.ID == request.AccountGroupId).Select(z =>
                    new ResultAccountGroupWithIdDto()
                    {
                        Name = z.Name,
                        Description = z.Description,
                        Color = z.Color,
                        Code = z.Code,
                        Nature=z.Nature,
                        IsAlways=z.IsAlways
                    }).AsQueryable();
            if (qryAccountGroup.Count()!=0)
            {
                ResultAccountGroupWithIdDto resultAccountGroup = qryAccountGroup.FirstOrDefault();
                string strMessage = "The record found";
                return new ResultDto<ResultAccountGroupWithIdDto>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = resultAccountGroup
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultAccountGroupWithIdDto>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = null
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
            return new ResultDto<ResultAccountGroupWithIdDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = null
            };
        }
    }
}