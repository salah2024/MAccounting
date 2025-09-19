using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.InsertSupplierCircular;
using Accounting.Application.Services.Supplier.SupplierCircular.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Supplier;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Supplier.SupplierCircular.Commands.InsertSupplierCircular;

public class InsertSupplierCircularService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IInsertSupplierCircularService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    public ResultDto<ResultInsertSupplierCircularDto> InsertSupplierCircular(NewSupplierCircularFrm request)
    {
        clsSupplierCircular supplierCircular = new clsSupplierCircular
        {
            CreatorId = _userId,
            InsertDateTime = _now,
            SupplierInfoId = request.SupplierInfoId,
            Description = request.Description,
            Topic = request.Topic
        };
        _context.SupplierCirculars.Add(supplierCircular);
        _context.SaveChanges();

        return new ResultDto<ResultInsertSupplierCircularDto>
        {
            Data = new ResultInsertSupplierCircularDto
            {
                SupplierCircularId = supplierCircular.ID,
            },
            IsSuccess = true,
            ListCount = 1,
            Message = ConstantKeys.InsertDoneSuccessfully
        };
    }
}
