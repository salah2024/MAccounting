using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetPropertyWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Property.Queries.GetPropertyWithId;

public class GetPropertyWithIdService: IGetPropertyWithIdService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetPropertyWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultGetPropertyWithIdDto> GetPropertyWithId(RequestPropertyWithIdDto Request)
    {
        try
        {
            ResultGetPropertyWithIdDto Property = _context.Properties.Where(x => x.ID == Request.PropertyId)
                .Select(x => new ResultGetPropertyWithIdDto()
                {
                    Name = x.Name,
                    Description = x.Description,
                    lstSubProperties = x.PropertySubProperties.Where(x => x.PropertyId == Request.PropertyId)
                        .Select(item => new SubPropertyForGetPropertyWithIdDto
                        {
                            Id = item.SubProperty.ID,
                            Name = item.SubProperty.Name,
                            Description = item.SubProperty.Description
                        }).ToList(),
                }).FirstOrDefault();
            return new ResultDto<ResultGetPropertyWithIdDto>()
            {
                Data = Property,
                IsSuccess = true,
                Message = "The record found",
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

            return new ResultDto<ResultGetPropertyWithIdDto>()
            {
                Data = new ResultGetPropertyWithIdDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}