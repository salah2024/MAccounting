using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Queries;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.Function;
using Accounting.Common.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetNotPrintedInvoiceDrafts;

public class GetNotPrintedInvoiceDraftsService(IDataBaseContext context) : IGetNotPrintedInvoiceDraftsService
{
    private readonly IDataBaseContext _context = context;

    public async Task<ResultDto<List<ResultGetNotPrintedInvoiceDraftsDto>>> ExecuteAsync(RequestGetNotPrintedInvoiceDraftsDto request)
    {
        var result = new ResultDto<List<ResultGetNotPrintedInvoiceDraftsDto>>();

        var query = _context.InvoiceDrafts
            .Where(x => x.IsConfirm)
            .Where(x => x.IsPrinted == request.ShowOnlyPrinted)
            .OrderByDescending(x => x.InsertDateTime)
            .Select(x => new ResultGetNotPrintedInvoiceDraftsDto
            {
                Id = x.ID,
                Number = x.Number,
                ConfirmDateTime = FunctionPublic.ConvertToPersianDateWithOutAt(x.ConfirmDateTime)!,
                CustomerFullName = x.User.FirstName + " " + x.User.LastName,
                PhoneNumber = x.User.PhoneNumber!
            });

        var paginationResult = await query
            .GenericPaginationAsync(new RequestPagination(request.Page, PageItemsCount.Ten));

        result.Data = await paginationResult.Query.AsNoTracking().ToListAsync();
        result.ListCount = paginationResult.ItemsCount;
        result.IsSuccess = true;

        return result;
    }
}
