using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetPropertyForDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Property.Queries.GetPropertyForDetails;

public class GetPropertyForDetailsService: IGetPropertyForDetailsService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetPropertyForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultPropertyForDetailsDto> GetPropertyForDetails(RequestPropertyForDetailsDto Request)
    {
        try
        {
            ResultPropertyForDetailsDto Property = _context.Properties.Where(x => x.ID == Request.PropertyId)
                .Select(x => new ResultPropertyForDetailsDto()
                {
                    Name = x.Name,
                    Description = x.Description,
                    lstSubProperties = x.PropertySubProperties.Where(x => x.PropertyId == Request.PropertyId)
                        .Select(item => new SubPropertyForGetPropertyDetailsDto
                        {
                            Name = item.SubProperty.Name,
                            Description = item.SubProperty.Description
                        }).ToList(),
                }).FirstOrDefault();
            return new ResultDto<ResultPropertyForDetailsDto>()
            {
                Data = Property,
                IsSuccess = true,
                Message = "The record found",
            };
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

            return new ResultDto<ResultPropertyForDetailsDto>()
            {
                Data = new ResultPropertyForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}