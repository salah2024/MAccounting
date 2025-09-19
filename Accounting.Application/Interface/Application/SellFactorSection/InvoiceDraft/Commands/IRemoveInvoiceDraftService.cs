using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Commands;
public interface IRemoveInvoiceDraftService
{
    /// <summary>
    /// حذف پیش فاکتور کاربر
    /// </summary>
    /// <returns></returns>
    Task<ResultDto> ExecuteAsync();
}
