using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceMedia;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceMedia;

public class GetAllCustomerPlaceMediaService : IGetAllCustomerPlaceMediaService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllCustomerPlaceMediaService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllCustomerPlaceMediaDto>> GetAllCustomerPlaceMedia(RequestGetAllCustomerPlaceMediaDto request)
    {
        try
        {
            List<ResultGetAllCustomerPlaceMediaDto> result = _context.CustomerPlaceMedias.Include(x => x.Media).ThenInclude(x => x.MediaType)
                .Where(x => x.CustomerPlaceId == request.CustomerPlaceId).Select(
                    x => new ResultGetAllCustomerPlaceMediaDto()
                    {
                        CustomerPlaceId = request.CustomerPlaceId,
                        MediaId = x.Media.ID,
                        MediaTypeName = x.Media.MediaType.Name,
                        FileName = x.Media.FileName,
                        FilePath = x.Media.FilePath,
                        Order = x.Order,
                    }).OrderBy(x => x.Order).ToList();

            return new ResultDto<List<ResultGetAllCustomerPlaceMediaDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = result,
                ListCount = result.Count()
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
            return new ResultDto<List<ResultGetAllCustomerPlaceMediaDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllCustomerPlaceMediaDto>(),
                ListCount = 0
            };
        }
    }
}