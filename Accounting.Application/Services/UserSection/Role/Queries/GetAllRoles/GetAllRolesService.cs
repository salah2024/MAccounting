using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Role.Queries.GetAllRoles;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.UserSection.Role.Queries.GetAllRoles;

public class GetAllRolesService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllRolesService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid? LanguageId = httpContextAccessor.HttpContext?.GetUserLanguageIdFromToken();

    public ResultDto<List<ResultAllRolesDto>> GetAllRoles(RequestAllRolesDto Request)
    {
        Guid languageId = LanguageId != null ? LanguageId.Value : new Guid();
        int rowsCount = 0;
        var qryAllRole = _context.Roles.Include(z => z.RoleTranslates).Select(p => new ResultAllRolesDto
        {
            Id = p.Id,
            Name = p.RoleTranslates.FirstOrDefault(r => r.LanguageId == languageId) != null ?
                   p.RoleTranslates.First(r => r.LanguageId == languageId).Name : p.Name,
            Description = p.Description,
        }).AsQueryable();


        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<ResultAllRolesDto> lstAllRoles = new List<ResultAllRolesDto>();
        if (qryAllRole != null)
        {
            //if (strParameter.Length == 0)
            //{
            //    lstAllRoles = qryAllRole.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            //}
            //else
            if (strParameter.Contains("All") || strParameter[0] == "")
            {
                qryAllRole = qryAllRole.Where(x => x.Name.Contains(strSearchValue) || x.Description.Contains(strSearchValue));
                lstAllRoles = qryAllRole.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "name":
                            {
                                qryAllRole = qryAllRole.Where(x => x.Name.Contains(strSearchValue));
                                break;
                            }
                        case "description":
                            {
                                qryAllRole = qryAllRole.Where(x => x.Description.Contains(strSearchValue));
                                break;
                            }
                        default:
                            break;
                    }
                }
                lstAllRoles = qryAllRole.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }

            string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
            return new ResultDto<List<ResultAllRolesDto>>()
            {
                Data = lstAllRoles,
                IsSuccess = true,
                Message = strMessage,
                ListCount = rowsCount
            };
        }
        else
        {
            string strMessage = ConstantKeys.ListErrorMessageOccurred; //"An error occurred while listing";
            return new ResultDto<List<ResultAllRolesDto>>()
            {
                Data = new List<ResultAllRolesDto>(),
                IsSuccess = false,
                Message = strMessage,
                ListCount = 0
            };
        }
    }
}