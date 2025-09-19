using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetCustomerPlaceMediaWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetCustomerPlaceMediaWithId;

public class GetCustomerPlaceMediaWithIdService: IGetCustomerPlaceMediaWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetCustomerPlaceMediaWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultCustomerPlaceMediaWithIdDto> GetCustomerPlaceMediaWithId(RequestCustomerPlaceMediaWithIdDto Request)
    {
        try
        {
            var CustomerMedia = _context.CustomerPlaceMedias.Include(x=>x.Media)
                .Where(x => x.MediaId == Request.CustomerPlaceMediaId).FirstOrDefault();
            string FilePath = CustomerMedia.Media.FilePath + "/" + CustomerMedia.Media.FileName;

            return new ResultDto<ResultCustomerPlaceMediaWithIdDto>()
            {
                IsSuccess = true,
                Message = "the file was returned correctly",
                Data = new ResultCustomerPlaceMediaWithIdDto
                {
                    ContentType = CustomerMedia.Media.ContentType,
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

            return new ResultDto<ResultCustomerPlaceMediaWithIdDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultCustomerPlaceMediaWithIdDto()
            };
        }
    }
}