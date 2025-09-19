using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Category.Commands.GetAllCategoryMedia;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoryMedia;

public class GetAllCategoryMediaService: IGetAllCategoryMediaService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllCategoryMediaService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllCategoryMediaDto>> GetAllCategoryMedia(RequestGetAllCategoryMediaDto request)
    {
        try
        {
            List<ResultGetAllCategoryMediaDto> result = _context.CategoryMedias.Include(x=>x.Media).ThenInclude(x=>x.MediaType)
                .Where(x => x.CategoryId == request.CategoryId).Select(
                    x => new ResultGetAllCategoryMediaDto()
                    {
                        CategoryMediaId= x.ID,
                        CategoryId = request.CategoryId,
                        MediaId = x.Media.ID,
                        MediaTypeName = x.Media.ContentType,
                        FileName = x.Media.FileName,
                        FilePath = x.Media.FilePath,
                        Order = x.Order,
                    }).OrderBy(x=>x.Order).ToList();

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllCategoryMediaDto>>()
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
            return new ResultDto<List<ResultGetAllCategoryMediaDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllCategoryMediaDto>(),
                ListCount = 0
            };
        }
    }
}