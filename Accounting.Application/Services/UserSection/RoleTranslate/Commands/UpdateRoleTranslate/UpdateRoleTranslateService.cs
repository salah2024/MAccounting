using Accounting.Application.Interface.UserSection.RoleTranslate.Commands.UpdateRoleTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.UserSection.RoleTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.RoleTranslate.Commands.UpdateRoleTranslate;

public class UpdateRoleTranslateService: IUpdateRoleTranslateService
{
    private IDataBaseContext _context;

    public UpdateRoleTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateRoleTranslate(UpdateRoleTranslateFrm reqFrm)
    {
        var result = _context.RoleTranslates.FirstOrDefault(t => t.ID == reqFrm.RoleTranslateId);
        if (result != null)
        {
            result.Name = reqFrm.Name;
            result.Description = reqFrm.Description;
            result.UpdateDateTime = DateTime.Now;
            result.LanguageId = reqFrm.LanguageId;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Update was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "The record was not found"
            };
        }
    }
}