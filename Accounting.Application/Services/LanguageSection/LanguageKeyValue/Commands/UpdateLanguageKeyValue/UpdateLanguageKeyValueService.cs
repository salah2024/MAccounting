using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Commands.UpdateLanguageKeyValue;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.LanguageSection.LanguageKeyValue.Commands.UpdateLanguageKeyValue;

public class UpdateLanguageKeyValueService : IUpdateLanguageKeyValueService
{
    private IDataBaseContext _context;
    public UpdateLanguageKeyValueService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateLanguageKeyValue(UpdateLanguageKeyValueFrm Request)
    {
        try
        {
            var CurrentLanguageKeyValue = _context.LanguageKeyValues.FirstOrDefault(l => l.ID == Request.LanguageKeyValueId);
            if (CurrentLanguageKeyValue != null)
            {
                CurrentLanguageKeyValue.Name = Request.Name;
                CurrentLanguageKeyValue.Description = Request.Description;
                CurrentLanguageKeyValue.UpdateDateTime = DateTime.Now;
                _context.SaveChanges();
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = "عملیات بروزرسانی با موفقیت انجام شد",
                };
            }
            else
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "زبان مورد نظر در سیستم یافت نشد",
                };
            }
        }
        catch (Exception)
        {

            return new ResultDto
            {
                IsSuccess = false,
                Message = "خطای ناشناخته ! مجددا تلاش نمایید",
            };
        }
    }
}