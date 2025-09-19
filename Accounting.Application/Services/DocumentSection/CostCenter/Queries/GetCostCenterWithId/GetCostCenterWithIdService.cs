using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetCostCenterWithId;
using Accounting.Common.Dto;
using System.Reflection;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetCostCenterWithId;

public class GetCostCenterWithIdService: IGetCostCenterWithIdService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetCostCenterWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultCostCenterDto> GetCostCenterWithId(RequestCostCenterDto Request)
    {
        try
        {
            var qryCostCenter = _context.CostCenters.Where(x=>x.ID == Request.CostCenterId)
                .Select(x => new ResultCostCenterDto()
                {
                    Code=x.Code,
                    ParentId=x.ParentId,
                    Name=x.Name,
                    Description=x.Description
                }).AsQueryable();
            if (qryCostCenter.Count() != 0)
            {
                ResultCostCenterDto ResultCostCenter = qryCostCenter.FirstOrDefault();
                return new ResultDto<ResultCostCenterDto>()
                {
                    Data = ResultCostCenter,
                    IsSuccess = true,
                    Message = "The record found",
                };
            }
            else
            {
                return new ResultDto<ResultCostCenterDto>()
                {
                    Data = null,
                    IsSuccess = false,
                    Message = "The record was not found",
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "";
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

            return new ResultDto<ResultCostCenterDto>()
            {
                Data = null,
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}