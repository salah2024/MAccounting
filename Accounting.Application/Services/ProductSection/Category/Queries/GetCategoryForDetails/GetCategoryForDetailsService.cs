using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetCategoryForDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Category.Queries.GetCategoryForDetails;

public class GetCategoryForDetailsService: IGetCategoryForDetailsService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetCategoryForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultCategoryForDetailsDto> GetCategoryForDetails(RequestCategoryForDetailsDto Request)
    {
        try
        {
            var qryCategory = _context.Categories.Where(x=>x.ID == Request.CategoryId)
                .Select(x => new ResultCategoryForDetailsDto()
                {
                    ParentName = x.Category.Name,
                    Name = x.Name,
                    Description = x.Description
                }).AsQueryable();
            if (qryCategory.Count() != 0)
            {
                ResultCategoryForDetailsDto ResultCategory = qryCategory.FirstOrDefault();
                return new ResultDto<ResultCategoryForDetailsDto>()
                {
                    Data = ResultCategory,
                    IsSuccess = true,
                    Message = "The record found",
                };
            }
            else
            {
                return new ResultDto<ResultCategoryForDetailsDto>()
                {
                    Data = new ResultCategoryForDetailsDto(),
                    IsSuccess = false,
                    Message = "The record was not found",
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);

            string strMessage = "An error occurred while getting details";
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

            return new ResultDto<ResultCategoryForDetailsDto>()
            {
                Data = new ResultCategoryForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}