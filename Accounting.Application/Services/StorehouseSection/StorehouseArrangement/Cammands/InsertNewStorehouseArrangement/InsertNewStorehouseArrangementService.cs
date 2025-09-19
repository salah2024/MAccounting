using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Commands.InsertNewStorehouseArrangement;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Forms.InsertNewStorehouseArrangement;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.StoreHouse;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Cammands.InsertNewStorehouseArrangement;



public class InsertNewStorehouseArrangementService: IInsertNewStorehouseArrangementService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertNewStorehouseArrangementService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultInsertNewStorehouseArrangementDto> InsertNewStorehouseArrangement(NewStorehouseArrangementFrm request)
    {
        try
        {
            clsStorehouse StorehouseArrangement = new clsStorehouse
            {
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                ParentId=request.ParentId
            };
            _context.Storehouses.Add(StorehouseArrangement);
            _context.SaveChanges();

            string strMessage = "insert was done correctly";
            ResultInsertNewStorehouseArrangementDto Result = new ResultInsertNewStorehouseArrangementDto
            {
                StorehouseArrangementId = StorehouseArrangement.ID
            };
            return new ResultDto<ResultInsertNewStorehouseArrangementDto>
            {
                Data = Result,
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
                ApplicationName = "Error"
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<ResultInsertNewStorehouseArrangementDto>
            {
                Data = new ResultInsertNewStorehouseArrangementDto(),
                IsSuccess = false,
                Message = strMessage
            };
        }
    }

}