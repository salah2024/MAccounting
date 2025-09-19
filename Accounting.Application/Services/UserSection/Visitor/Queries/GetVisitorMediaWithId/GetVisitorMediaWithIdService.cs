using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorMediaWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Media;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorMediaWithId;

public class GetVisitorMediaWithIdService: IGetVisitorMediaWithIdService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetVisitorMediaWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultVisitorMediaWithIdDto> GetVisitorMediaWithId(RequestVisitorMediaWithIdDto Request)
    {
        try
        {
            clsUserInfoMedia VisitorMedia = _context.UserInfoMedias.Include(x => x.Media).Where(x => x.ID == Request.VisitorMediaId).FirstOrDefault();
            string FilePath = VisitorMedia.Media.FilePath + "/" + VisitorMedia.Media.FileName;

            return new ResultDto<ResultVisitorMediaWithIdDto>()
            {
                IsSuccess = true,
                Message = "the file was returned correctly",
                Data = new ResultVisitorMediaWithIdDto
                {
                    ContentType = VisitorMedia.Media.ContentType,
                    FilePath = FilePath
                }
            };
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

            return new ResultDto<ResultVisitorMediaWithIdDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultVisitorMediaWithIdDto()
            };
        }
    }
}