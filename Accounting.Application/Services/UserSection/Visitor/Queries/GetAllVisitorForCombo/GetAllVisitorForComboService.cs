using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllVisitorForCombo;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetAllVisitorForCombo;

public class GetAllVisitorForComboService : IGetAllVisitorForComboService
{
    private readonly IDataBaseContext _dbContext;

    public GetAllVisitorForComboService(IDataBaseContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ResultDto<ResultGetAllVisitorForComboDto>> ExecuteAsync(RequestVisitorForCombo request)
    {
        var result = new ResultDto<ResultGetAllVisitorForComboDto>
        {
            IsSuccess = true,
            Data = new ResultGetAllVisitorForComboDto()
        };

        const int take = 2;

        var visitors = _dbContext.Users
            .Where(x => x.UserInRoles.Any(ur => ur.RoleId == ConstantKeys.VisitorRoleId))
            .Where(x => x.IsActive);

        if (!string.IsNullOrWhiteSpace(request.FullName))
        {
            request.FullName = request.FullName.Trim();
            visitors = visitors.Where(x => (x.FirstName + " " + x.LastName).Contains(request.FullName));
        }

        // تعداد کل آیتم های جدول
        var itemsCount = await visitors.LongCountAsync();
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

        // اگر کل صفحات فرضا 5 باشد و کاربر درخواست صفحه 6 را بکند باز هم صفحه آخر را برگشت میزنیم
        if (request.PageNumber >= pagesCount)
        {
            request.PageNumber = pagesCount;
            result.Data.IsLastPage = true;
        }

        var skip = (request.PageNumber - 1) * take;

        result.Data.Visitors = await visitors.OrderByDescending(x => x.InsertDateTime)
            .Skip(skip).Take(take).ToDictionaryAsync(x => x.Id, x => x.FirstName + " " + x.LastName);

        return result;
    }
}
