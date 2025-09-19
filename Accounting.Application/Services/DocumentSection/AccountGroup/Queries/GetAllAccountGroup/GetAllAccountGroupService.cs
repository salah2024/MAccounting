using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAllAccountGroup;

public class GetAllAccountGroupService : IGetAllAccountGroupService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllAccountGroupService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public  ResultDto<List<ResultGetAllAccountGroupDto>> GetAllAccountGroup(RequestGetAllAccountGroupDto request)
    {
        try
        {
            int rowsCount = 0;
            var result = _context.AccountingHeads.Where(x=>x.ParentId==null).Select(
                x => new ResultGetAllAccountGroupDto()
                {
                    AccountGroupId = x.ID,
                    Name = x.Name,
                    Description = x.Description,
                    Color = x.Color,
                    Code = x.Code,
                    TypeText = x.IsAlways == true ? "Always" : "Temporary",
                    NatureText = x.BaseInfo.Name
                }).AsQueryable();

            if (result.Count() > 0)
            {
                string strMessage = "The list was returned correctly";
                List<ResultGetAllAccountGroupDto> resultGetAllAccountGroup = result.ToPaged(request.Page, request.PageSize, out rowsCount).ToList();
                return new ResultDto<List<ResultGetAllAccountGroupDto>>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = resultGetAllAccountGroup,
                    ListCount = rowsCount
                };
            }
            else
            {
                string strMessage = "An error occurred while listing";
                return new ResultDto<List<ResultGetAllAccountGroupDto>>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = new List<ResultGetAllAccountGroupDto>(),
                    ListCount = rowsCount
                };
            }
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
            return new ResultDto<List<ResultGetAllAccountGroupDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllAccountGroupDto>(),
                ListCount = 0
            };
        }
    }
}