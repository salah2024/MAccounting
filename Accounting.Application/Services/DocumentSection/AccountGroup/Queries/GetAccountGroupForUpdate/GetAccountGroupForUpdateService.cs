using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetAccountGroupForUpdate;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAccountGroupForUpdate
{
    public class GetAccountGroupForUpdateService : IGetAccountGroupForUpdateService
    {
        private readonly IDataBaseContext _context;
        private readonly IAppLogService _appLogService;

        public GetAccountGroupForUpdateService(IDataBaseContext context, IAppLogService appLogService)
        {
            _context = context;
            _appLogService = appLogService;
        }
        public ResultDto<ResultAccountGroupForUpdateDto> GetAccountGroupForUpdate(RequestAccountGroupForUpdateDto request)
        {
            try
            {
                var qurAccountGroup = _context.AccountingHeads.Include(ah=>ah.BaseInfo)
                    .Where(a => a.IsDeleted == false && a.ID == request.AccountGroupId)
                    .Select(x => new ResultAccountGroupForUpdateDto()
                    {
                        AccountGroupId = x.ID,
                        NatureId = x.Nature,
                        NatureName = x.BaseInfo.Name,
                        Name = x.Name,
                        Description = x.Description,
                        Color = x.Color,
                        Code = x.Code,
                        TypeText= x.IsAlways == true ? "Always" : "Temporary"
                    }).AsQueryable();
                if (qurAccountGroup.Count() != 0)
                {
                    ResultAccountGroupForUpdateDto resultAccountGroup = qurAccountGroup.FirstOrDefault();
                    string strMessage = "The record found";
                    return new ResultDto<ResultAccountGroupForUpdateDto>()
                    {
                        IsSuccess = true,
                        Message = strMessage,
                        Data = resultAccountGroup
                    };
                }
                else
                {
                    string strMessage = "The record was not found";
                    return new ResultDto<ResultAccountGroupForUpdateDto>()
                    {
                        IsSuccess = false,
                        Message = strMessage,
                        Data = new ResultAccountGroupForUpdateDto()
                    };
                }
            }
            catch
            {
                LoggedSave loggedSave = new LoggedSave(_appLogService);
                string strMessage = "Error In System";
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
                return new ResultDto<ResultAccountGroupForUpdateDto>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new ResultAccountGroupForUpdateDto()
                };
            }

        }
    }
}
