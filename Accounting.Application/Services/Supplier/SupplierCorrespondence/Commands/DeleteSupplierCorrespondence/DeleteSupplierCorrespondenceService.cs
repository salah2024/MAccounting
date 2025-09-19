using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.DeleteSupplierCorrespondence;
using Accounting.Application.Services.DateTimeSection;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.DeleteSupplierCircular;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Supplier;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Stimulsoft.Blockly.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Commands.DeleteSupplierCorrespondence;

public class DeleteSupplierCorrespondenceService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeleteSupplierCorrespondenceService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    public async Task<ResultDto> DeleteSupplierCorrespondence(DeleteSupplierCorrespondenceFrm request)
    {
        clsSupplierCorrespondence supplierCorrespondence = await _context.SupplierCorrespondences.FirstOrDefaultAsync(x => x.ID == request.Id);

        if (supplierCorrespondence != null)
        {
            supplierCorrespondence.IsDeleted = true;
            supplierCorrespondence.DeleterId = _userId;
            supplierCorrespondence.RemoveDateTime = _now;
            _context.SaveChangesAsync();
        }
        else
        {
            return new ResultDto
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound
            };
        }
        return new ResultDto
        {
            IsSuccess = true,
            Message = ConstantKeys.UpdateDoneSuccessfully
        };
    }
}