using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetProductMediaWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Media;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Product.Queries.GetProductMediaWithId;

public class GetProductMediaWithIdService: IGetProductMediaWithIdService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetProductMediaWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultProductMediaWithIdDto> GetProductMediaWithId(RequestProductMediaWithIdDto Request)
    {
        try
        {
            clsProductMedia ProductMedia = _context.ProductMedias.Include(x => x.Media).Where(x => x.ID == Request.ProductMediaId).FirstOrDefault();
            string FilePath = ProductMedia.Media.FilePath + "/" + ProductMedia.Media.FileName;

            return new ResultDto<ResultProductMediaWithIdDto>()
            {
                IsSuccess = true,
                Message = "the file was returned correctly",
                Data = new ResultProductMediaWithIdDto
                {
                    ContentType = ProductMedia.Media.ContentType,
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

            return new ResultDto<ResultProductMediaWithIdDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultProductMediaWithIdDto()
            };
        }
    }

}