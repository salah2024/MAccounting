using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DistributeSection.Circular.Commands.DeleteCircular;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Distribute;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DistributeSection.Circular.Commands.DeleteCircular;

public class DeleteCircularService(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor) : IDeleteCircularService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();
    public async Task<ResultDto> ActiveDeactiveCircular(RequestDeleteCircularDto Request)
    {
        clsCircular? Circular = await _context.Circulars.FirstOrDefaultAsync(x => x.ID == Request.CircularId);
        if (Circular != null)
        {
            Circular.IsDeleted = true;
            Circular.RemoveDateTime = _now;
            Circular.DeleterId = _userId;
            await _context.SaveChangesAsync();
        }

        string Message = ConstantKeys.DeleteDoneSuccessfully;
        return new ResultDto
        {
            IsSuccess = true,
            Message = Message
        };
    }
}
