using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language.Commands.UpdateLanguage;
using Accounting.Application.Services.LanguageSection.Language.Forms;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.LanguageSection.Language.Commands.UpdateLanguage;

public class UpdateLanguageService : IUpdateLanguageService
{
    private readonly IDataBaseContext _context;
    public UpdateLanguageService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateLanguage(UpdateLanguageFrm Request)
    {
        try
        {
            var CurrentLanguage = _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").FirstOrDefault(l => l.ID == Request.LanguageId);
            if (CurrentLanguage != null)
            {
                CurrentLanguage.Name = Request.Name;
                CurrentLanguage.Description = Request.Description;
                CurrentLanguage.UpdateDateTime = DateTime.Now;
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