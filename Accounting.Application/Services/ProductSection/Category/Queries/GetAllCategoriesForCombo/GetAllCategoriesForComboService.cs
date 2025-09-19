using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetAllCategoriesForCombo;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoriesForCombo;

public class GetAllCategoriesForComboService(IDataBaseContext dbContext, IHttpContextAccessor httpContextAccessor) : IGetAllCategoriesForComboService
{
    private readonly IDataBaseContext _dbContext = dbContext;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();

    public async Task<ResultDto<ResultGetAllCategoriesForComboDto>> ExecuteAsync(RequestGetAllCategoriesForComboDto request)
    {
        var result = new ResultDto<ResultGetAllCategoriesForComboDto>();
        try
        {
            result.IsSuccess = true;
            result.Data = new ResultGetAllCategoriesForComboDto();
            const int take = 2;

            var categories = _dbContext.Categories.AsQueryable();

            if (request.GuildId != null)
            {
                categories = categories.Where(x => x.CategoryGuilds.Any(cg => cg.GuildId == request.GuildId));
            }

            if (!string.IsNullOrWhiteSpace(request.Title))
            {
                request.Title = request.Title.Trim();
                categories = categories.Where(x =>
                    x.CategoryTranslates.Any(ct => ct.LanguageId == LanguageId)
                        ? x.CategoryTranslates.Single(ct => ct.LanguageId == LanguageId).Name.Contains(request.Title)
                        : x.Name.Contains(request.Title));
            }

            // تعداد کل صفحات جدول
            var itemsCount = await categories.LongCountAsync();
            // تعداد کل صفحات قابل نمایش
            var pagesCount = (int)Math.Ceiling(
                (decimal)itemsCount / take
            );

            // اگر صفحه آمده کمتر از یک باشد صفحه یک را نمایش میدهیم
            if (request.PageNumber < 1)
                request.PageNumber = 1;

            // اگر رکوردی داخل جدول وجود نداشته باشد تعداد کل صفحات صفر به دست میاید
            if (pagesCount == 0)
                pagesCount = 1;

            // اگر کل صفحات فرضن 5 باشد و کاربر درخواست صفحه 6 را بکند باز هم صفحه آخر را برگشت میزنیم
            if (request.PageNumber >= pagesCount)
            {
                request.PageNumber = pagesCount;
                result.Data.IsLastPage = true;
            }

            var skip = (request.PageNumber - 1) * take;

            result.Data.Categories = await categories.Include(x => x.CategoryTranslates)
                .OrderByDescending(x => x.InsertDateTime)
                .Skip(skip).Take(take).ToDictionaryAsync(x => x.ID, x => x.CategoryTranslates
                    .Any(gt => gt.LanguageId == LanguageId)
                    ? x.CategoryTranslates.Single(gt => gt.LanguageId == LanguageId).Name : x.Name);

            return result;
        }
        catch
        {
            result.Message = ConstantKeys.ListErrorMessageOccurred;
            return result;
        }
    }
}