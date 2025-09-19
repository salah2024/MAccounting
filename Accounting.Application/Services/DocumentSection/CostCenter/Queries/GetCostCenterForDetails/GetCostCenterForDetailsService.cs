using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetCostCenterForDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetCostCenterForDetails;

public class GetCostCenterForDetailsService: IGetCostCenterForDetailsService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetCostCenterForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultCostCenterForDetailsDto> GeCostCenterForDetails(RequestCostCenterForDetailsDto Request)
    {
        try
        {
            var qryCostCenter = _context.CostCenters.Where(x=>x.ID == Request.CostCenterId)
                .Select(x => new ResultCostCenterForDetailsDto()
                {
                    ParentName = x.CostCenter.Name,
                    Name=x.Name,
                    Description=x.Description
                }).AsQueryable();
            if (qryCostCenter.Count() != 0)
            {
                ResultCostCenterForDetailsDto ResultCostCenter = qryCostCenter.FirstOrDefault();
                return new ResultDto<ResultCostCenterForDetailsDto>()
                {
                    Data = ResultCostCenter,
                    IsSuccess = true,
                    Message = "The record found",
                };
            }
            else
            {
                return new ResultDto<ResultCostCenterForDetailsDto>()
                {
                    Data = new ResultCostCenterForDetailsDto(),
                    IsSuccess = false,
                    Message = "The record was not found",
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);

            string strMessage = ex.Message;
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

            return new ResultDto<ResultCostCenterForDetailsDto>()
            {
                Data = new ResultCostCenterForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}