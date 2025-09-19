using Accounting.Application.Interface.Common.GetAllRoles;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Common.GetAllRolesCommon;

public class GetAllRolesCommonService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllRolesCommonService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid? LanguageId = httpContextAccessor.HttpContext?.GetUserLanguageIdFromToken();

    public async Task<ResultDto<List<ResultAllRolesCommonDto>>> GetAllRoles()
    {
        Guid languageId = LanguageId != null ? LanguageId.Value : new Guid();
        List<ResultAllRolesCommonDto> AllRole = await _context.Roles.Include(z => z.RoleTranslates).Select(p => new ResultAllRolesCommonDto
        {
            Id = p.Id,
            Name = p.RoleTranslates.FirstOrDefault(r => r.LanguageId == languageId) != null ?
                   p.RoleTranslates.First(r => r.LanguageId == languageId).Name : p.Name,
        }).ToListAsync();

        return new ResultDto<List<ResultAllRolesCommonDto>>
        {
            IsSuccess = true,
            Data = AllRole,
            Message = ConstantKeys.ListMessageCorrectly,
            ListCount = AllRole.Count,
        };
    }
}