using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DistributeSection.VisitorRoutes.Commands.InsertNewVisitorRoute;
using Accounting.Application.Interface.DistributeSection.VisitorRoutes.Commands.UpdateVisitorRoute;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;
using Accounting.Application.Services.DistributeSection.VisitorBasePlan.Commands.InsertNewVisitorConstantRoute;
using Accounting.Application.Services.DistributeSection.VisitorBasePlan.Commands.UpdateVisitorConstantRoute;
using AutoMapper;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Distribute;

public class VisitorPlanFacad : IVisitorPlanFacad
{
    #region Constructor

    private readonly IMapper _mapper;
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;

    #endregion

    public VisitorPlanFacad(
        IDataBaseContext context,
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor,
        IDateTimeService dateTimeService)
    {
        _context = context;
        _mapper = mapper;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }

    private IInsertNewVisitorPlaneService? _insertNewVisitorRouteService;
    public IInsertNewVisitorPlaneService InsertNewVisitorPlanService
    {
        get
        {
            return _insertNewVisitorRouteService ??= new InsertNewVisitorPlanService(_context, _mapper, _dateTimeService, _httpContextAccessor);
        }
    }

    private IUpdateVisitorPlaneService? _updateVisitorPlaneService;
    public IUpdateVisitorPlaneService UpdateVisitorPlaneService
    {
        get
        {
            return _updateVisitorPlaneService ??= new UpdateVisitorConstantRouteService(_context, _mapper);
        }
    }
}