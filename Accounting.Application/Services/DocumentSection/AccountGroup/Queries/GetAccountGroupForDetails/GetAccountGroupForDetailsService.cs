using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetAccountGroupForDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAccountGroupForDetails;

public class GetAccountGroupForDetailsService : IGetAccountGroupForDetailsService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAccountGroupForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultAccountGroupForDetailsDto> GetAccountGroupForDetails(RequestAccountGroupForDetailsDto request)
    {
        try
        {
            var qurAccountGroup = _context.AccountingHeads
                .Where(a=>a.ID == request.AccountGroupId)
                .Select(x => new ResultAccountGroupForDetailsDto()
                {
                    NatureId = x.Nature,
                    Name = x.Name,
                    Description = x.Description,
                    Color = x.Color,
                    Code = x.Code,
                    IsAlwaysText = x.IsAlways == true ? "Yes" : "No"
                }).AsQueryable();
            if (qurAccountGroup.Count() != 0)
            {
                ResultAccountGroupForDetailsDto resultAccountGroup = qurAccountGroup.FirstOrDefault();
                string strMessage = "The record found";
                return new ResultDto<ResultAccountGroupForDetailsDto>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = resultAccountGroup
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultAccountGroupForDetailsDto>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new ResultAccountGroupForDetailsDto()
                };
            }
        }
        catch (Exception e)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = e.Message;
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = strMessage,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Information,
                ApplicationName = "Information"
            };
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<ResultAccountGroupForDetailsDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultAccountGroupForDetailsDto()
            };
        }
    }
}