using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllVisitorMedia;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetAllVisitorMedia;

public class GetAllVisitorMediaService: IGetAllVisitorMediaService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllVisitorMediaService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllVisitorMediaDto>> GetAllVisitorMedia(RequestGetAllVisitorMediaDto request)
    {
        try
        {
            List<ResultGetAllVisitorMediaDto> result = _context.UserInfoMedias.Include(x => x.Media).ThenInclude(x => x.MediaType)
                .Where(x => x.UserInfoId == request.VisitorId).Select(
                    x => new ResultGetAllVisitorMediaDto()
                    {
                        VisitorId = request.VisitorId,
                        MediaId = x.Media.ID,
                        MediaTypeName = x.Media.MediaType.Name,
                        FileName = x.Media.FileName,
                        FilePath = x.Media.FilePath,
                        Order = x.Order,
                    }).OrderBy(x => x.Order).ToList();

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllVisitorMediaDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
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
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<List<ResultGetAllVisitorMediaDto>>
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}