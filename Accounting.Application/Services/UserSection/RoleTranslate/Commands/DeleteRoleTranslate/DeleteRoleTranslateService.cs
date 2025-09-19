using Accounting.Application.Interface.UserSection.RoleTranslate.Commands.DeleteRoleTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.RoleTranslate.Commands.DeleteRoleTranslate;

public class DeleteRoleTranslateService: IDeleteRoleTranslateService
{
    private IDataBaseContext _context;

    public DeleteRoleTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteRoleTranslate(RequestDeleteRoleTranslateDto reqFrm)
    {
        var roleTranslate = _context.RoleTranslates.FirstOrDefault(g => g.ID == reqFrm.Id);
        if (roleTranslate != null)
        {
            roleTranslate.IsDeleted = true;
            roleTranslate.RemoveDateTime = DateTime.Now;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Delete was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "No record found"
            };
        }
    }
}