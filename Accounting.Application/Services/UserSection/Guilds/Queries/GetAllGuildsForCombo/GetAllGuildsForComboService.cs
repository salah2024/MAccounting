using Accounting.Application.Interface.UserSection.Guilds.Queries.GetAllGuildsForCombo;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Accounting.Application.Interface.OtherSection.Context;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;

namespace Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuildsForCombo;

public class GetAllGuildsForComboService(IDataBaseContext dbContext, IHttpContextAccessor httpContextAccessor) : IGetAllGuildsForComboService
{
    private readonly IDataBaseContext _dbContext = dbContext;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();

    public async Task<ResultDto<ResultGetAllGuildsForComboDto>> ExecuteAsync(RequestGetAllGuildsForComboDto request)
    {
        var result = new ResultDto<ResultGetAllGuildsForComboDto>();
        try
        {
            result.IsSuccess = true;
            result.Data = new ResultGetAllGuildsForComboDto();
            const int take = 2;

            var guilds = _dbContext.Guilds.AsQueryable();

            if (request.CategoryId != null)
            {
                guilds = guilds.Where(x => x.CategoryGuilds.Any(cg => cg.CategoryId == request.CategoryId));
            }

            if (!string.IsNullOrWhiteSpace(request.Title))
            {
                request.Title = request.Title.Trim();
                guilds = guilds.Where(x =>
                    x.GuildsTranslates.Any(gt => gt.LanguageId == LanguageId)
                        ? x.GuildsTranslates.Single(gt => gt.LanguageId == LanguageId).Name.Contains(request.Title)
                        : x.Name.Contains(request.Title));
            }

            // تعداد کل صفحات جدول
            var itemsCount = await guilds.LongCountAsync();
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

            result.Data.Guilds = await guilds.Include(x => x.GuildsTranslates)
                .OrderByDescending(x => x.InsertDateTime)
                .Skip(skip).Take(take).ToDictionaryAsync(x => x.ID, x => x.GuildsTranslates
                    .Any(gt => gt.LanguageId == LanguageId)
                    ? x.GuildsTranslates.Single(gt => gt.LanguageId == LanguageId).Name : x.Name);

            return result;
        }
        catch
        {
            result.Message = ConstantKeys.ListErrorMessageOccurred;
            return result;
        }
    }
}
