using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.UserGroupTranslate.Commands.UpdateUserGroupTranslate;
using Accounting.Application.Services.UserSection.UserGroupTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.UserGroupTranslate.Commands.UpdateUserGroupTranslate;

public class UpdateUserGroupTranslateService: IUpdateUserGroupTranslateService
{
    private IDataBaseContext _context;

    public UpdateUserGroupTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateUserGroupTranslate(UpdateUserGroupTranslateFrm reqFrm)
    {
        var result = _context.UserGroupTranslates.FirstOrDefault(u => u.ID == reqFrm.UserGroupTranslateId);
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