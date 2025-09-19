using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.UserGroup.Queries.GetAllUserGroupForCombo;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.UserSection.UserGroup.Queries.GetAllUserGroupForCombo;

public class GetAllUserGroupForComboService : IGetAllUserGroupForComboService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllUserGroupForComboService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllUserGroupForComboDto>> GetAllUserGroupForCombo(ResultGetTokenDto resultGetTokenDto)
    {
        try
        {
            Guid LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
            List<ResultGetAllUserGroupForComboDto> lstResultGetAllUserGroupForComboDto = _context.UserGroups.Select(x =>
                new ResultGetAllUserGroupForComboDto()
                {
                    UserGroupId = x.ID,
                    Name = x.UserGroupTranslates.FirstOrDefault(u=>u.LanguageId == LanguageId)!=null?
                        x.UserGroupTranslates.FirstOrDefault(u=>u.LanguageId == LanguageId).Name:x.Name,
                    ParentId=x.ParentId
                }).ToList();

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllUserGroupForComboDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = lstResultGetAllUserGroupForComboDto
            };
        }
        catch(Exception ex)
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

            return new ResultDto<List<ResultGetAllUserGroupForComboDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllUserGroupForComboDto>()
            };
        }
    }
}