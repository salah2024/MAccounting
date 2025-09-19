using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllAccountingHead;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Services.UserSection.UserGroup.Queries.GetAllUserGroup;

public class GetAllUserGroupService: IGetAllUserGroupService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllUserGroupService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultAllUserGroupDto>> GetAllUserGroup(RequestAllUserGroupDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        try
        {
            Guid LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
            int rowsCount = 0;
            var AllUserGroupQry = _context.UserGroups.OrderBy(z => z.InsertDateTime).Select(p => new ResultAllUserGroupDto()
            {
                UserGroupId = p.ID,
                Color = p.Color,
                Name = p.UserGroupTranslates.FirstOrDefault(x=>x.LanguageId==LanguageId)!=null?
                    p.UserGroupTranslates.FirstOrDefault(x=>x.LanguageId==LanguageId).Name:p.Name,
                Description = p.UserGroupTranslates.FirstOrDefault(x => x.LanguageId == LanguageId) != null ?
                    p.UserGroupTranslates.FirstOrDefault(x => x.LanguageId == LanguageId).Description : p.Description,
                ParentId = p.ParentId
            });
            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultAllUserGroupDto> lstResultAllUserGroup = new List<ResultAllUserGroupDto>();
            if (AllUserGroupQry != null)
            {
                //if (strParameter.Length == 0)
                //{
                //    lstResultAllUserGroup = AllUserGroupQry.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                //}
                //else 
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    AllUserGroupQry = AllUserGroupQry.Where(x => x.Name.Contains(strSearchValue) || x.Description.Contains(strSearchValue));
                    lstResultAllUserGroup = AllUserGroupQry.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }
                else
                {
                    foreach (var item in strParameter)
                    {
                        switch (item.ToLower())
                        {
                            case "name":
                            {
                                AllUserGroupQry = AllUserGroupQry.Where(x => x.Name.Contains(strSearchValue));
                                break;
                            }
                            case "description":
                            {
                                AllUserGroupQry = AllUserGroupQry.Where(x => x.Description.Contains(strSearchValue));
                                break;
                            }
                            default:
                                break;
                        }
                    }
                    lstResultAllUserGroup = AllUserGroupQry.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }

                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultAllUserGroupDto>>()
                {
                    Data = lstResultAllUserGroup,
                    Message = strMessage,
                    IsSuccess = true,
                    ListCount = rowsCount
                };
            }
            else
            {
                string strMessage = "An error occurred while listing";
                return new ResultDto<List<ResultAllUserGroupDto>>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new List<ResultAllUserGroupDto>(),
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

            return new ResultDto<List<ResultAllUserGroupDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultAllUserGroupDto>(),
                ListCount = 0
            };
        }
    }
}