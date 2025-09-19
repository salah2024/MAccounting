using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Commands.UpdateBaseInfoTypeTranslate;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Commands.UpdateBaseInfoTypeTranslate;

public class UpdateBaseInfoTypeTranslateService: IUpdateBaseInfoTypeTranslateService
{
    private IDataBaseContext _context;
    public UpdateBaseInfoTypeTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto UpdateBaseInfoTypeTranslate(UpdateBaseInfoTypeTranslateFrm reqFrm)
    {
        var result = _context.BaseInfoTypeTranslates.FirstOrDefault(c => c.ID == reqFrm.BaseInfoTypeTranslateId);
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