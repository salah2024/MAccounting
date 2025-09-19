using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language.Commands.DeleteLanguage;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.LanguageSection.Language.Commands.DeleteLanguage;

public class DeleteLanguageService : IDeleteLanguageService
{
    private readonly IDataBaseContext _context;
    public DeleteLanguageService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteLanguage(RequestDeleteLanguageDto Request)
    {
        try
        {
            var CurrentLanguage = _context.BaseInfos.FirstOrDefault(l => l.ID == Request.LanguageId);
            if (CurrentLanguage != null)
            {
                CurrentLanguage.IsDeleted = true;
                CurrentLanguage.RemoveDateTime = DateTime.Now;
                _context.SaveChanges();
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = "عملیات حذف با موفقیت انجام شد",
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