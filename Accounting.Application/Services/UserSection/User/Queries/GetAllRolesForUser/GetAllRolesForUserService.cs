using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetAllRolesForUser;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Queries.GetAllRolesForUser;

public class GetAllRolesForUserService: IGetAllRolesForUserService
{
    private readonly IDataBaseContext _context;
    public GetAllRolesForUserService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultAllRolesForUserDto>> GetAllRolesForUser(ResultGetTokenDto resultGetTokenDto)
    {
        var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
        int rowsCount = 0;
        var qryAllRole = _context.Roles.Select(p => new ResultAllRolesForUserDto()
        {
            Id = p.Id,
            Name = p.RoleTranslates.FirstOrDefault(r => r.LanguageId == languageId) != null ?
                p.RoleTranslates.FirstOrDefault(r => r.LanguageId == languageId).Name : p.Name,
        }).AsQueryable();
        List<ResultAllRolesForUserDto> lstAllRoles = new List<ResultAllRolesForUserDto>();
        string strMessage = "The list was returned correctly";
        lstAllRoles = qryAllRole.ToList();
        return new ResultDto<List<ResultAllRolesForUserDto>>()
        {
            Data = lstAllRoles,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}