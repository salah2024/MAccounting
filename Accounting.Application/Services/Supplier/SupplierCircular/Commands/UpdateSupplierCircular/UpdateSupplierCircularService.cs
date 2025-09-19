using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.UpdateSupplierCircular;
using Accounting.Application.Services.Supplier.SupplierCircular.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Supplier;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Supplier.SupplierCircular.Commands.UpdateSupplierCircular;

public class UpdateSupplierCircularService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IUpdateSupplierCircularService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    public async Task<ResultDto> UpdateSupplierCircular(UpdateSupplierCircularFrm request)
    {
        clsSupplierCircular? supplierCircular = await _context.SupplierCirculars.FirstOrDefaultAsync(x => x.ID == request.Id);

        if (supplierCircular != null)
        {
            supplierCircular.SupplierInfoId = request.SupplierInfoId;
            supplierCircular.Topic = request.Topic;
            supplierCircular.Description = request.Description;
            supplierCircular.UpdateDateTime = _now;
            supplierCircular.UpdaterId = _userId;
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
