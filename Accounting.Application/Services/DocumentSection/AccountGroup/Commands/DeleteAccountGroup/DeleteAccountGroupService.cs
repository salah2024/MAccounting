using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Commands.DeleteAccountGroup;
using Accounting.Common.Dto;
using Accounting.Common.Constants;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Common.IdentityToolkit;

namespace Accounting.Application.Services.DocumentSection.AccountGroup.Commands.DeleteAccountGroup;

public class DeleteAccountGroupService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeleteAccountGroupService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    public ResultDto DeleteAccountGroup(RequestDeleteAccountGroupDto request)
    {
        var result = _context.AccountingHeads.FirstOrDefault(a => a.ID == request.AccountGroupId);
        if (result != null)
        {
            result.IsDeleted = true;
            result.RemoveDateTime = _now;
            result.DeleterId = _userId;
            _context.SaveChanges();

            string strMessage = ConstantKeys.DeleteDoneSuccessfully;// "Delete was successful";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound;// "The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}