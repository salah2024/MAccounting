using Accounting.Application.Interface.UserSection.RoleTranslate.Commands.InsertRoleTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.UserSection.RoleTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Application.Services.UserSection.RoleTranslate.Commands.InsertRoleTranslate;

public class InsertRoleTranslateService: IInsertRoleTranslateService
{
    private IDataBaseContext _context;

    public InsertRoleTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultInsertRoleTranslateDto> InsertRoleTranslate(NewRoleTranslateFrm reqFrm)
    {
        clsRoleTranslate roleTranslate = new clsRoleTranslate()
        {
            RoleId = reqFrm.RoleId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId

        };
        _context.RoleTranslates.Add(roleTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertRoleTranslateDto>()
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertRoleTranslateDto()
            {
                RoleTranslateId = roleTranslate.ID
            }
        };
    }
}