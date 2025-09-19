using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Customer.Queries.GetAllCustomerMedia;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Customer.Queries.GetAllCustomerMedia;

public class GetAllCustomerMediaService: IGetAllCustomerMediaService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllCustomerMediaService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllCustomerMediaDto>> GetAllCustomerMedia(RequestGetAllCustomerMediaDto request)
    {
        try
        {
            List<ResultGetAllCustomerMediaDto> result = _context.UserInfoMedias.Include(x => x.Media).ThenInclude(x => x.MediaType)
                .Where(x => x.UserInfoId == request.CustomerId).Select(
                    x => new ResultGetAllCustomerMediaDto()
                    {
                        CustomerId = request.CustomerId,
                        MediaId = x.Media.ID,
                        MediaTypeName = x.Media.MediaType.Name,
                        FileName = x.Media.FileName,
                        FilePath = x.Media.FilePath,
                        Order = x.Order,
                    }).OrderBy(x => x.Order).ToList();

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllCustomerMediaDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = result,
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
            return new ResultDto<List<ResultGetAllCustomerMediaDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllCustomerMediaDto>(),
                ListCount = 0
            };
        }
    }
}