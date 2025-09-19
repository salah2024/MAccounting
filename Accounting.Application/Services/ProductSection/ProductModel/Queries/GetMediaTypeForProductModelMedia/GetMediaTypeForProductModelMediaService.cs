using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetMediaTypeForProductModelMedia;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetMediaTypeForProductModelMedia;

public class GetMediaTypeForProductModelMediaService: IGetMediaTypeForProductModelMediaService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetMediaTypeForProductModelMediaService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultMediaTypeForProductModelMediaDto>> GetMediaTypeForProductModelMedia()
    {
        try
        {
            var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "mediatype").Select(x => new ResultMediaTypeForProductModelMediaDto()
            {
                Id = x.ID,
                Name = x.Name,
                Order = x.Order
            }).OrderBy(x => x.Order).ToList();

            return new ResultDto<List<ResultMediaTypeForProductModelMediaDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = BaseInfo,
                ListCount = BaseInfo.Count()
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
            return new ResultDto<List<ResultMediaTypeForProductModelMediaDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultMediaTypeForProductModelMediaDto>(),
                ListCount = 0
            };
        }
    }
}