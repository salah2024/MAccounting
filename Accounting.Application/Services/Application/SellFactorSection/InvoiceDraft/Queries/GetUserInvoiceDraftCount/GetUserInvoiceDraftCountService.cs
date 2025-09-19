using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Queries;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetUserInvoiceDraftCount;

public class GetUserInvoiceDraftCountService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor) : IGetUserInvoiceDraftCountService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<ResultDto<int>> ExecuteAsync()
    {
        var userId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var result = new ResultDto<int>
        {
            Data = await _context.InvoiceDrafts.Where(x => !x.IsConfirm)
                .Where(x => x.UserId == userId)
                .SelectMany(x => x.Products)
                .SumAsync(x => x.Count),
            IsSuccess = true
        };
        return result;
    }
}