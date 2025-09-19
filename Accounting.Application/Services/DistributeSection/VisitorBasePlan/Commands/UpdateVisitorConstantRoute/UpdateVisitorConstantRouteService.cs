using Accounting.Application.Interface.DistributeSection.VisitorRoutes.Commands.UpdateVisitorRoute;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.DistributeSection.VisitorBasePlan.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Distribute;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DistributeSection.VisitorBasePlan.Commands.UpdateVisitorConstantRoute;

public class UpdateVisitorConstantRouteService : IUpdateVisitorPlaneService
{
    private readonly IDataBaseContext _context;
    private readonly IMapper _mapper;

    public UpdateVisitorConstantRouteService(
        IDataBaseContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ResultDto> ExecuteAsync(UpdateVisitorConstantRouteFrm reqFrm)
    {
        var result = new ResultDto();

        var visitorPlan = await _context.VisitorBasePlans.SingleOrDefaultAsync(x => x.ID == reqFrm.Id);
        if (visitorPlan is null)
        {
            result.Message = ConstantKeys.RecordNotFound;
            return result;
        }

        // تاریخ پایان باید بزرگتر از تاریخ شروع باشد
        if (reqFrm.ToDate != null)
        {
            if (reqFrm.FromDate >= reqFrm.ToDate)
            {
                result.Message = "To data must be greater than from date";
                return result;
            }
        }

        var visitorPlanToAdd = _mapper.Map<clsVisitorBasePlan>(reqFrm);
        _context.VisitorBasePlans.Update(visitorPlanToAdd);
        await _context.SaveChangesAsync();

        result.IsSuccess = true;
        result.Message = ConstantKeys.UpdateDoneSuccessfully;
        return result;
    }
}