using Accounting.Application.Interface.UserSection.UserGroupTranslate.Commands.InsertUserGroupTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.UserManager;
using Accounting.Application.Services.UserSection.UserGroupTranslate.Forms;

namespace Accounting.Application.Services.UserSection.UserGroupTranslate.Commands.InsertUserGroupTranslate;

public class InsertUserGroupTranslateService: IInsertUserGroupTranslateService
{
    private IDataBaseContext _context;

    public InsertUserGroupTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultInsertUserGroupTranslateDto> InsertUserGroupTranslate(NewUserGroupTranslateFrm reqFrm)
    {
        clsUserGroupTranslate userGroupTranslate = new clsUserGroupTranslate()
        {
            UserGroupId = reqFrm.UserGroupId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId,
        };
        _context.UserGroupTranslates.Add(userGroupTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertUserGroupTranslateDto>()
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertUserGroupTranslateDto()
            {
                UserGroupTranslateId = userGroupTranslate.ID
            }
        };
    }
}