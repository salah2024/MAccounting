using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.UpdateSupplierCorrespondence;
using Accounting.Application.Services.DateTimeSection;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.InsertSupplierCircular;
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

namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Commands.UpdateSupplierCorrespondence;

public class UpdateSupplierCorrespondenceService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IUpdateSupplierCorrespondenceService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    public async Task<ResultDto> UpdateSupplierCorrespondence(UpdateSupplierCorrespondenceFrm request)
    {
        clsSupplierCorrespondence? currentSupplierCorrespondence = await _context.SupplierCorrespondences.Where(x => x.ID == request.Id).FirstOrDefaultAsync();
        if (currentSupplierCorrespondence != null)
        {
            currentSupplierCorrespondence.SupplierInfoId = request.SupplierInfoId;
            currentSupplierCorrespondence.UserFullName = request.UserFullName;
            currentSupplierCorrespondence.UserFromOtherCallNumberId = request.UserFromOtherCallNumberId;
            currentSupplierCorrespondence.Dialog = request.Dialog;
            currentSupplierCorrespondence.UpdateDateTime = _now;
            currentSupplierCorrespondence.UpdaterId = _userId;
        }
        _context.SaveChangesAsync();

        return new ResultDto
        {
            IsSuccess = true,
            ListCount = 1,
            Message = ConstantKeys.InsertDoneSuccessfully
        };
    }
}