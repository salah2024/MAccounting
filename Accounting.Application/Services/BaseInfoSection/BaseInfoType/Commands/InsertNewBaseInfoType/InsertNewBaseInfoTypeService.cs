using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Commands.InsertNewBaseInfoType;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Forms.InsertNewBaseInfoType;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.BaseInfo;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoType.Commands.InsertNewBaseInfoType;

public class InsertNewBaseInfoTypeService: IInsertNewBaseInfoTypeService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertNewBaseInfoTypeService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultInsertNewBaseInfoTypeDto> InsertNewBaseInfoType(NewBaseInfoTypeFrm reqFrm)
    {
        try
        {
            var existNameBaseInfoType = _context.BaseInfoTypes.Any(b => b.Name == reqFrm.Name);
            if (!existNameBaseInfoType)
            {
                clsBaseInfoType BaseInfoType = new clsBaseInfoType()
                {
                    Name = reqFrm.Name,
                    Description = reqFrm.Description,
                };
                _context.BaseInfoTypes.Add(BaseInfoType);
                _context.SaveChanges();

                string strMessage = "insert was done correctly";
                return new ResultDto<ResultInsertNewBaseInfoTypeDto>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = new ResultInsertNewBaseInfoTypeDto()
                    {
                        BaseInfoTypeId = BaseInfoType.ID
                    }
                };
            }
            else
            {
                return new ResultDto<ResultInsertNewBaseInfoTypeDto>()
                {
                    IsSuccess = false,
                    Message = "The entered name is duplicate",
                    Data = new ResultInsertNewBaseInfoTypeDto()
                };
            }
                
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

            return new ResultDto<ResultInsertNewBaseInfoTypeDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertNewBaseInfoTypeDto()
            };
        }
    }
}