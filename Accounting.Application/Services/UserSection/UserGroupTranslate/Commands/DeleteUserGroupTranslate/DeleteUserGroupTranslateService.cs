using Accounting.Application.Interface.UserSection.UserGroupTranslate.Commands.DeleteUserGroupTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.UserGroupTranslate.Commands.DeleteUserGroupTranslate;

public class DeleteUserGroupTranslateService: IDeleteUserGroupTranslateService
{
    private IDataBaseContext _context;

    public DeleteUserGroupTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteUserGroupTranslate(RequestDeleteUserGroupTranslateDto reqFrm)
    {
        var result = _context.UserGroupTranslates.FirstOrDefault(u => u.ID == reqFrm.Id);
        if (result != null)
        {
            result.IsDeleted = true;
            result.RemoveDateTime = DateTime.Now;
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