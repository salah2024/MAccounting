using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetCategoryWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Category.Queries.GetCategoryWithId;

public class GetCategoryWithIdService: IGetCategoryWithIdService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetCategoryWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultGetCategoryWithIdDto> GetCategoryWithId(RequestCategoryWithIdDto Request)
    {
        try
        {
            var qryCategory = _context.Categories.Where(x => x.ID == Request.CategoryId)
                .Select(x => new ResultGetCategoryWithIdDto()
                {
                    Code = x.Code,
                    ParentId = x.ParentId,
                    Name = x.Name,
                    Description = x.Description
                }).AsQueryable();
            if (qryCategory.Count() != 0)
            {
                ResultGetCategoryWithIdDto ResultCategory = qryCategory.FirstOrDefault();
                return new ResultDto<ResultGetCategoryWithIdDto>()
                {
                    Data = ResultCategory,
                    IsSuccess = true,
                    Message = "The record found",
                };
            }
            else
            {
                return new ResultDto<ResultGetCategoryWithIdDto>()
                {
                    Data = new ResultGetCategoryWithIdDto(),
                    IsSuccess = false,
                    Message = "The record was not found",
                };
            }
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

            return new ResultDto<ResultGetCategoryWithIdDto>()
            {
                Data = new ResultGetCategoryWithIdDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}