using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Queries.GetNotPrintedInvoiceDrafts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Queries;

public interface IGetNotPrintedInvoiceDraftsService
{
    /// <summary>
    /// گرفتن پیش فاکتور ها
    /// </summary>
    /// <returns></returns>
    Task<ResultDto<List<ResultGetNotPrintedInvoiceDraftsDto>>> ExecuteAsync(RequestGetNotPrintedInvoiceDraftsDto request);
}
