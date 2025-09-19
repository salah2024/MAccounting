using Accounting.Application.Interface.RouteSection.Area.Commands.InsertNewArea;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.RouteSection.Area.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.RouteManagement;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.Area.Commands.InsertNewArea;

public class InsertNewAreaService: IInsertNewAreaService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertNewAreaService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context=context;
        _appLogService=appLogService;
    }
    public ResultDto<ResultInsertNewAreaDto> InsertNewArea(NewAreaFrm request)
    {
        try
        {
            clsArea Area = new clsArea
            {
                ProvinceCityId = request.ProvinceCityId,
                Name = request.Name,
                Lang=request.Lang,
                Lat=request.Lat,
                Order = _context.Areas.OrderByDescending(x=>x.Order).ToList().Count == 0 ? 1 : _context.Areas.OrderByDescending(x=>x.Order).FirstOrDefault().Order + 1
            };
            _context.Areas.Add(Area);
            _context.SaveChanges();

            string strMessage = "insert was done correctly";
            ResultInsertNewAreaDto ResultInsertNewArea = new ResultInsertNewAreaDto
            {
                AreaId = Area.ID,
            };
            return new ResultDto<ResultInsertNewAreaDto>
            {
                Data = ResultInsertNewArea,
                IsSuccess = true,
                Message = strMessage
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while inserting";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName= "Error"
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<ResultInsertNewAreaDto>
            {
                Data = new ResultInsertNewAreaDto(),
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}