using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.InsertNewSupplierCorrespondence;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.InsertSupplierCircular;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Supplier;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Commands.InsertNewSupplierCorrespondence;

public class InsertNewSupplierCorrespondenceService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IInsertNewSupplierCorrespondenceService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    public ResultDto<ResultInsertSupplierCircularDto> InsertNewSupplierCorrespondence(NewSupplierCorrespondenceFrm request)
    {
        clsSupplierCorrespondence SupplierCorrespondence = new clsSupplierCorrespondence
        {
            CreatorId = _userId,
            InsertDateTime = _now,
            SupplierInfoId = request.SupplierInfoId,
            UserFromOtherCallNumberId = request.UserFromOtherCallNumberId,
            UserFullName = request.UserFullName,
            Dialog = request.Dialog,
        };
        _context.SupplierCorrespondences.Add(SupplierCorrespondence);
        _context.SaveChanges();

        return new ResultDto<ResultInsertSupplierCircularDto>
        {
            Data = new ResultInsertSupplierCircularDto
            {
                SupplierCircularId = SupplierCorrespondence.ID,
            },
            IsSuccess = true,
            ListCount = 1,
            Message = ConstantKeys.InsertDoneSuccessfully
        };
    }
}
