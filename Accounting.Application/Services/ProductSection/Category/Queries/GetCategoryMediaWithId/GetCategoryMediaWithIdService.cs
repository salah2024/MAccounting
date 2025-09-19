using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetCategoryMediaWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Media;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Category.Queries.GetCategoryMediaWithId;

public class GetCategoryMediaWithIdService: IGetCategoryMediaWithIdService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetCategoryMediaWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultCategoryMediaWithIdDto> GetCategoryMediaWithId(RequestCategoryMediaWithIdDto Request)
    {
        try
        {
            clsCategoryMedia CategoryMedia = _context.CategoryMedias.Include(x=>x.Media).Where(x => x.ID == Request.CategoryMediaId).FirstOrDefault();
            string FilePath = CategoryMedia.Media.FilePath+"/" + CategoryMedia.Media.FileName;

            return new ResultDto<ResultCategoryMediaWithIdDto>()
            {
                IsSuccess = true,
                Message = "the file was returned correctly",
                Data = new ResultCategoryMediaWithIdDto
                {
                    ContentType= CategoryMedia.Media.ContentType,
                    FilePath=FilePath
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

            return new ResultDto<ResultCategoryMediaWithIdDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultCategoryMediaWithIdDto()
            }; 
        }
    }
}