using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetAllCostCenter;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetAllCostCenter;

public class GetAllCostCenterService : IGetAllCostCenterService
{
    private IDataBaseContext _context;
    private IAppLogService   _appLogService;

    public GetAllCostCenterService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllCostCenterDto>> GetAllCostCenter()
    {
        try
        {
            int rowsCount = 0;
            var qurGetAllCostCenter = _context.CostCenters.Select(x => new ResultGetAllCostCenterDto()
            {
                Id = x.ID,
                ParentId = x.ParentId,
                Name = x.Name,
                Description = x.Description,
                Code = x.Code
            }).ToList();
            if (qurGetAllCostCenter.Count() > 0)
            {
                var result = qurGetAllCostCenter.ToList();
                return new ResultDto<List<ResultGetAllCostCenterDto>>()
                {
                    IsSuccess = true,
                    Message = "The list was returned correctly",
                    Data = result,
                    ListCount = rowsCount
                };
            }
            else
            {
                   
                return new ResultDto<List<ResultGetAllCostCenterDto>>()
                {
                    IsSuccess = true,
                    Message = "The list is empty",
                    Data = new List<ResultGetAllCostCenterDto>(),
                    ListCount = rowsCount
                };
            }
               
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
            return new ResultDto<List<ResultGetAllCostCenterDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = null,
                ListCount = 0
            };
        }
    }
}