using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Commands.UpdateBaseInfoTranslate;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Commands.UpdateBaseInfoTranslate;

public class UpdateBaseInfoTranslateService: IUpdateBaseInfoTranslateService
{
    private IDataBaseContext _context;
    public UpdateBaseInfoTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto UpdateBaseInfoTranslate(UpdateBaseInfoTranslateFrm reqFrm)
    {
        var result = _context.BaseInfoTranslates.FirstOrDefault(c => c.ID == reqFrm.BaseInfoTranslateId);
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