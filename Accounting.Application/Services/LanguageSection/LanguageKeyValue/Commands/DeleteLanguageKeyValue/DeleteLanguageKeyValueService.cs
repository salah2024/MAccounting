using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Commands.DeleteLanguageKeyValue;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.LanguageSection.LanguageKeyValue.Commands.DeleteLanguageKeyValue;

public class DeleteLanguageKeyValueService : IDeleteLanguageKeyValueService
{
    private IDataBaseContext _context;
    public DeleteLanguageKeyValueService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteLanguageKeyValue(RequestDeleteLanguageKeyValueDto request)
    {
        try
        {
            var CurrentLanguageKeyValue = _context.LanguageKeyValues.FirstOrDefault(L => L.ID == request.LanguageKeyValueId);
            if (CurrentLanguageKeyValue != null)
            {
                CurrentLanguageKeyValue.IsDeleted = true;
                CurrentLanguageKeyValue.RemoveDateTime = DateTime.Now;
                _context.SaveChanges();
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = "عملیات حذف با موفقیت انجام شد"
                };
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = "رکورد مورد نظر در سیستم یافت نشد"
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