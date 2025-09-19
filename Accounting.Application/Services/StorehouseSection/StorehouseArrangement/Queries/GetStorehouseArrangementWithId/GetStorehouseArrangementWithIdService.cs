using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Queries.GetStorehouseArrangementWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Queries.GetStorehouseArrangementWithId;



public class GetStorehouseArrangementWithIdService: IGetStorehouseArrangementWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetStorehouseArrangementWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetStorehouseArrangementWithIdDto> GetStorehouseArrangementWithId(RequestGetStorehouseArrangementWithIdDto Request)
    {
        try
        {
            var qryGetStorehouseWithId = _context.Storehouses.Where(x => x.ID == Request.StorehouseArrangementId)
                .Select(x => new ResultGetStorehouseArrangementWithIdDto()
                {

                    Name = x.Name,
                    Description = x.Description,
                    Code=x.Code,
                }).AsQueryable();
            if (qryGetStorehouseWithId.Count() != 0)
            {
                string strMessage = "The record found";
                ResultGetStorehouseArrangementWithIdDto ResultGetStorehouseWithId = qryGetStorehouseWithId.FirstOrDefault();
                return new ResultDto<ResultGetStorehouseArrangementWithIdDto>()
                {
                    Data = ResultGetStorehouseWithId,
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto<ResultGetStorehouseArrangementWithIdDto>()
                {
                    Data = new ResultGetStorehouseArrangementWithIdDto(),
                    IsSuccess = false,
                    Message = strMessage,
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

            return new ResultDto<ResultGetStorehouseArrangementWithIdDto>()
            {
                Data = new ResultGetStorehouseArrangementWithIdDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}