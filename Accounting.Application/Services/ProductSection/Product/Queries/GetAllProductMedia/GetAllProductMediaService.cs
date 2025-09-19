using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetAllProductMedia;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Product.Queries.GetAllProductMedia;

public class GetAllProductMediaService: IGetAllProductMediaService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllProductMediaService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllProductMediaDto>> GetAllProductMedia(RequestGetAllProductMediaDto request)
    {
        try
        {
            List<ResultGetAllProductMediaDto> result = _context.ProductMedias.Include(x => x.Media).ThenInclude(x => x.MediaType)
                .Where(x => x.ProductId == request.ProductId).Select(
                    x => new ResultGetAllProductMediaDto()
                    {
                        ProductMediaId = x.ID,
                        ProductId = request.ProductId,
                        MediaId = x.Media.ID,
                        MediaTypeName = x.Media.MediaType.Name,
                        FileName = x.Media.FileName,
                        FilePath = x.Media.FilePath
                    }).ToList();

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllProductMediaDto>>()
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
            return new ResultDto<List<ResultGetAllProductMediaDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllProductMediaDto>(),
                ListCount = 0
            };
        }
    }
}