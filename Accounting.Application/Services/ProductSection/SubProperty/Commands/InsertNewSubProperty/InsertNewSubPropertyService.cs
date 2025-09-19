using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.SubProperty.Commands.InsertNewSubProperty;
using Accounting.Application.Services.ProductSection.SubProperty.Forms.InsertNewSubProperty;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.PropertySubProperty;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.SubProperty.Commands.InsertNewSubProperty;

public class InsertNewSubPropertyService: IInsertNewSubPropertyService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public InsertNewSubPropertyService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultInsertNewSubPropertyDto> InsertNewSubProperty(NewSubPropertyFrm reqFrm)
    {
        try
        {
            clsSubProperty SubProperty = new clsSubProperty()
            {
                Name = reqFrm.Name,
                Description = reqFrm.Description,
            };
            _context.SubProperties.Add(SubProperty);
            _context.SaveChanges();

            return new ResultDto<ResultInsertNewSubPropertyDto>()
            {
                IsSuccess = true,
                Message = "insert was Success",
                Data = new ResultInsertNewSubPropertyDto()
                {
                    SubPropertyId = SubProperty.ID
                }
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
            return new ResultDto<ResultInsertNewSubPropertyDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertNewSubPropertyDto()
            };
        }
    }
}