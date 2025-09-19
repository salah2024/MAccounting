using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.RoleTask.Queries.GetRolesForCombo;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.RoleTask.Queries.GetRolesForCombo;

public class GetRolesForComboService: IGetRolesForComboService
{
    private readonly IDataBaseContext _context;
    public GetRolesForComboService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultAllRolesForComboDto>> GetRolesForCombo()
    {
        var qryAllRole = _context.Roles.Select(p => new ResultAllRolesForComboDto()
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
        }).AsQueryable();
        List<ResultAllRolesForComboDto> lstAllRoles = new List<ResultAllRolesForComboDto>();
        if (qryAllRole != null)
        {
            lstAllRoles = qryAllRole.ToList();
        }
        string strMessage = "The list was returned correctly";

        return new ResultDto<List<ResultAllRolesForComboDto>>()
        {
            Data = lstAllRoles,
            IsSuccess = true,
            Message = strMessage,
        };
    }
}