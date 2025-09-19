using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllCustomerMedia;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerMedia;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerMediaIraq;

public class GetAllCustomerMediaIraqService: IGetAllCustomerMediaIraqService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllCustomerMediaIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllCustomerMediaIraqDto>> GetAllCustomerMediaIraq(RequestGetAllCustomerMediaIraqDto request)
    {
        try
        {
            List<ResultGetAllCustomerMediaIraqDto> result = _context.UserInfoMedias.Include(x => x.Media).ThenInclude(x => x.MediaType)
                .Where(x => x.UserInfoId == request.CustomerId).Select(
                    x => new ResultGetAllCustomerMediaIraqDto()
                    {
                        CustomerId = request.CustomerId,
                        MediaId = x.Media.ID,
                        MediaTypeName = x.Media.MediaType.Name,
                        FileName = x.Media.FileName,
                        FilePath = x.Media.FilePath,
                        Order = x.Order,
                    }).OrderBy(x => x.Order).ToList();

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllCustomerMediaIraqDto>>()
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
            return new ResultDto<List<ResultGetAllCustomerMediaIraqDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllCustomerMediaIraqDto>(),
                ListCount = 0
            };
        }
    }
}