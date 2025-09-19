using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.DeleteSupplierCircular;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Supplier;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Supplier.SupplierCircular.Commands.DeleteSupplierCircular;

public class DeleteSupplierCircularService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeleteSupplierCircularService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    public async Task<ResultDto> DeleteSupplierCircular(DeleteSupplierCircularFrm request)
    {
        clsSupplierCircular? supplierCircular = await _context.SupplierCirculars.FirstOrDefaultAsync(x => x.ID == request.Id);

        if (supplierCircular != null)
        {
            supplierCircular.IsDeleted = true;
            supplierCircular.DeleterId = _userId;
            supplierCircular.RemoveDateTime = _now;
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