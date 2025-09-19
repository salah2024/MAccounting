using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.SubProperty.Queries.GetSubPropertyForDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.SubProperty.Queries.GetSubPropertyForDetails;

public class GetSubPropertyForDetailsService: IGetSubPropertyForDetailsService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetSubPropertyForDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultSubPropertyForDetailsDto> GetSubPropertyForDetails(RequestSubPropertyForDetailsDto Request)
    {
        try
        {
            var qrySubProperty = _context.SubProperties.Where(x => x.ID == Request.SubPropertyId)
                .Select(x => new ResultSubPropertyForDetailsDto()
                {
                    Name = x.Name,
                    Description = x.Description
                }).AsQueryable();
            if (qrySubProperty.Count() != 0)
            {
                ResultSubPropertyForDetailsDto ResultSubProperty = qrySubProperty.FirstOrDefault();
                return new ResultDto<ResultSubPropertyForDetailsDto>()
                {
                    Data = ResultSubProperty,
                    IsSuccess = true,
                    Message = "The record found",
                };
            }
            else
            {
                return new ResultDto<ResultSubPropertyForDetailsDto>()
                {
                    Data = new ResultSubPropertyForDetailsDto(),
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

            return new ResultDto<ResultSubPropertyForDetailsDto>()
            {
                Data = new ResultSubPropertyForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}