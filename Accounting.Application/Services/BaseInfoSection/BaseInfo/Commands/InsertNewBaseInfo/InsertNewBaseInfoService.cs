using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Commands.InsertNewBaseInfo;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Forms.InsertNewBaseInfo;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.BaseInfo;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfo.Commands.InsertNewBaseInfo;

public class InsertNewBaseInfoService: IInsertNewBaseInfoService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertNewBaseInfoService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultInsertNewBaseInfoDto> InsertNewBaseInfo(NewBaseInfoFrm reqFrm)
    {
        try
        {
            clsBaseInfo BaseInfo = new clsBaseInfo()
            {
                Name = reqFrm.Name,
                Description = reqFrm.Description,
                BaseInfoTypeId=reqFrm.BaseInfoTypeId,
            };
            _context.BaseInfos.Add(BaseInfo);
            _context.SaveChanges();

            string strMessage = "insert was done correctly";
            return new ResultDto<ResultInsertNewBaseInfoDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultInsertNewBaseInfoDto()
                {
                    BaseInfoId = BaseInfo.ID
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

            return new ResultDto<ResultInsertNewBaseInfoDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertNewBaseInfoDto()
            };
        }
    }
}