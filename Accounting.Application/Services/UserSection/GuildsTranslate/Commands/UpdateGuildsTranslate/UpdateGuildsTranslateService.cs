using Accounting.Application.Interface.UserSection.GuildsTranslate.Commands.UpdateGuildsTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.UserSection.GuildsTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.GuildsTranslate.Commands.UpdateGuildsTranslate;

public class UpdateGuildsTranslateService: IUpdateGuildsTranslateService
{
    private IDataBaseContext _context;

    public UpdateGuildsTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateGuildsTranslate(UpdateGuildsTranslateFrm reqFrm)
    {
        var result = _context.GuildsTranslates.FirstOrDefault(g => g.ID == reqFrm.GuildsTranslateId);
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