using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Queries.GetAllStorehouseArrangementWithStorehouseId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Queries.GetAllStorehouseArrangementWithStorehouseId;



public class GetAllStorehouseArrangementWithStorehouseIdService: IGetAllStorehouseArrangementWithStorehouseIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllStorehouseArrangementWithStorehouseIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private List<ResultGetAllStorehouseArrangementWithStorehouseIdDto> GetAllSub(Guid StorehouseId,
        List<ResultGetAllStorehouseArrangementWithStorehouseIdDto> result,int Level)
    {
        List<ResultGetAllStorehouseArrangementWithStorehouseIdDto> lstStorehouseArrangement = _context.Storehouses.Where(x => x.ParentId == StorehouseId)
            .Select(p => new ResultGetAllStorehouseArrangementWithStorehouseIdDto()
            {
                Id = p.ID,
                ParentId = Level == 1 ? null : p.ParentId,
                Code = p.Code,
                Name = p.Name,
                Description = p.Description,
            }).ToList();
        foreach (var item in lstStorehouseArrangement)
        {
            if (item != null)
            {
                result.Add(item);
                GetAllSub(item.Id, result,++Level);
            }
        }
        return result;
    }
    public ResultDto<List<ResultGetAllStorehouseArrangementWithStorehouseIdDto>> GetAllStorehouseArrangementWithStorehouseId(RequestGetAllStorehouseArrangementWithStorehouseIdDto Request)
    {
        try
        {
            List<ResultGetAllStorehouseArrangementWithStorehouseIdDto> lstAllStorehouseArrangement = new List<ResultGetAllStorehouseArrangementWithStorehouseIdDto>();
            lstAllStorehouseArrangement = GetAllSub(Request.StorehouseId, lstAllStorehouseArrangement,1);
            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllStorehouseArrangementWithStorehouseIdDto>>()
            {
                Data = lstAllStorehouseArrangement,
                IsSuccess = true,
                Message = strMessage,
            };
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

            return new ResultDto<List<ResultGetAllStorehouseArrangementWithStorehouseIdDto>>()
            {
                IsSuccess = false,
                Message = strMessage,//خطا در لیست گیری صورت گرفت
                Data = new List<ResultGetAllStorehouseArrangementWithStorehouseIdDto>()
            };
        }
    }
}