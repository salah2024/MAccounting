using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCustomerMediaWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerMediaWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Media;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerMediaWithIdIraq;

public class GetCustomerMediaWithIdIraqService: IGetCustomerMediaWithIdIraqService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetCustomerMediaWithIdIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultCustomerMediaWithIdIraqDto> GetCustomerMediaWithIdIraq(RequestCustomerMediaWithIdIraqDto Request)
    {
        try
        {
            clsUserInfoMedia CustomerMedia = _context.UserInfoMedias.Include(x => x.Media).Where(x => x.ID == Request.CustomerMediaId).FirstOrDefault();
            string FilePath = CustomerMedia.Media.FilePath + "/" + CustomerMedia.Media.FileName;

            return new ResultDto<ResultCustomerMediaWithIdIraqDto>()
            {
                IsSuccess = true,
                Message = "the file was returned correctly",
                Data = new ResultCustomerMediaWithIdIraqDto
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

            return new ResultDto<ResultCustomerMediaWithIdIraqDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultCustomerMediaWithIdIraqDto()
            };
        }
    }
}