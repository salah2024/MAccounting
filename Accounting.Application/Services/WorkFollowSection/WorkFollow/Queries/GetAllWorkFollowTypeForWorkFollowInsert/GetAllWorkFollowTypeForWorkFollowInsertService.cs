using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollowTypeForWorkFollowInsert;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollowTypeForWorkFollowInsert;

public class GetAllWorkFollowTypeForWorkFollowInsertService: IGetAllWorkFollowTypeForWorkFollowInsertService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllWorkFollowTypeForWorkFollowInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultAllWorkFollowTypeForWorkFollowInsertDto>> GetAllWorkFollowTypeForWorkFollowInsert()
    {
        try
        {
            List<ResultAllWorkFollowTypeForWorkFollowInsertDto> ResultWorkFollowType = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "workfollow")
                .Select(x => new ResultAllWorkFollowTypeForWorkFollowInsertDto()
                {
                    Id = x.ID,
                    Name = x.Name,
                    Order = x.Order
                }).OrderBy(x => x.Order).ToList();
            return new ResultDto<List<ResultAllWorkFollowTypeForWorkFollowInsertDto>>
            {
                IsSuccess = true,
                Message = "The record found",
                Data = ResultWorkFollowType,
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while getting details";
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = strMessage
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<List<ResultAllWorkFollowTypeForWorkFollowInsertDto>>
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultAllWorkFollowTypeForWorkFollowInsertDto>(),
            };
        }
    }
}