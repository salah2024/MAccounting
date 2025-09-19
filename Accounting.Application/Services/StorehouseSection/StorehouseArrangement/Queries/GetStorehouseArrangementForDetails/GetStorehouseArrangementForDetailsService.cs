using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Queries.GetStorehouseArrangementForDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Queries.GetStorehouseArrangementForDetails;



public class GetStorehouseArrangementForDetailsService: IGetStorehouseArrangementForDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetStorehouseArrangementForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultStorehouseArrangementForDetailsDto> GetStorehouseArrangementForDetails(RequestStorehouseArrangementForDetailsDto Request)
    {
        try
        {
            var qryBaseInfo = _context.Storehouses.Where(x => x.ID == Request.StorehouseArrangementId)
                .Select(x => new ResultStorehouseArrangementForDetailsDto()
                {
                    Code = x.Code,
                    Name = x.Name,
                    Description = x.Description,
                }).AsQueryable();
            if (qryBaseInfo.Count() != 0)
            {
                ResultStorehouseArrangementForDetailsDto ResultBaseInfo = qryBaseInfo.FirstOrDefault();
                string strMessage = "The record found";
                return new ResultDto<ResultStorehouseArrangementForDetailsDto>()
                {
                    Data = ResultBaseInfo,
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultStorehouseArrangementForDetailsDto>()
                {
                    Data = new ResultStorehouseArrangementForDetailsDto(),
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while getting details";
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

            return new ResultDto<ResultStorehouseArrangementForDetailsDto>()
            {
                Data = new ResultStorehouseArrangementForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}