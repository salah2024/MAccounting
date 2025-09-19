using Accounting.Application.Interface.Application.SellFactorSection.InvoiceDraft.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.RemoveInvoiceDraft;

public class RemoveInvoiceDraftService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor) : IRemoveInvoiceDraftService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<ResultDto> ExecuteAsync()
    {
        var userId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var userInvoiceDraftId = await _context.InvoiceDrafts
            .Where(x => !x.IsConfirm)
            .Where(x => x.UserId == userId)
            .Select(x => x.ID)
            .FirstOrDefaultAsync();
        if (userInvoiceDraftId != Guid.Empty)
        {
            await _context.InvoiceDrafts.Where(x => x.ID == userInvoiceDraftId).ExecuteDeleteAsync();
        }

        return new ResultDto
        {
            IsSuccess = true
        };
    }
}
