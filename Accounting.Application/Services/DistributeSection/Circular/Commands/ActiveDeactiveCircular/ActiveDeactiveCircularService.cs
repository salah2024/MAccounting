using Accounting.Application.Interface.DistributeSection.Circular.Commands.ActiveDeactiveCircular;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Distribute;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DistributeSection.Circular.Commands.ActiveDeactiveCircular;

public class ActiveDeactiveCircularService(IDataBaseContext context) : IActiveDeactiveCircularService
{
    private readonly IDataBaseContext _context = context;
    public async Task<ResultDto> ActiveDeactiveCircular(RequestActiveDeactiveCircularDto Request)
    {
        clsCircular? Circular = await _context.Circulars.FirstOrDefaultAsync(x => x.ID == Request.CircularId);
        if (Circular != null)
        {
            Circular.IsActive = Request.ActiveDeactive;
            await _context.SaveChangesAsync();
        }

        string Message = "";
        if (Request.ActiveDeactive)
            Message = ConstantKeys.ActiveSuccess;
        else
            Message = ConstantKeys.DeActiveSuccess;

        return new ResultDto
        {
            IsSuccess = true,
            Message = Message
        };
    }
}