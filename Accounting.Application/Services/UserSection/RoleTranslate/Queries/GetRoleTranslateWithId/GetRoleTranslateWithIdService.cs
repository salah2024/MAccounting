using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.RoleTranslate.Queries.GetRoleTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.RoleTranslate.Queries.GetRoleTranslateWithId;

public class GetRoleTranslateWithIdService: IGetRoleTranslateWithIdService
{
    private IDataBaseContext _context;

    public GetRoleTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetRoleTranslateWithIdDto> GetRoleTranslateWithId(RequestGetRoleTranslateWithIdDto reqFrm)
    {
        ResultGetRoleTranslateWithIdDto getRoleTranslate = _context.TaskTranslates
            .Where(g => g.ID == reqFrm.RoleTranslateId)
            .Select(item => new ResultGetRoleTranslateWithIdDto()
            {
                Description = item.Description,
                Name = item.Name,
                LanguageId = item.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetRoleTranslateWithIdDto>()
        {
            Data = getRoleTranslate,
            IsSuccess = true,
            Message = "The record found"
        };
    }
}