using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.VisitorTarget;
using Accounting.Application.Interface.VisitorTargetSection.VisitorTarget.Commands.CreateVisitorTarget;
using Accounting.Application.Interface.VisitorTargetSection.VisitorTarget.Commands.DeleteVisitorTarget;
using Accounting.Application.Interface.VisitorTargetSection.VisitorTarget.Commands.UpdateVisitorTarget;
using Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Commands.CreateVisitorTarget;
using Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Commands.DeleteVisitorTarget;
using Accounting.Application.Services.VisitorTargetSection.VisitorTarget.Commands.UpdateVisitorTarget;
using AutoMapper;

namespace Accounting.Application.Services.OtherSection.FacadPattern.VisitorTarget;

public class VisitorTargetFacade : IVisitorTargetFacade
{
    private readonly IDataBaseContext _context;
    private readonly IMapper _mapper;
    private readonly IDateTimeService _dateTimeService;
    private readonly IApplicationUserManager _userManager;

    public VisitorTargetFacade(
        IDataBaseContext context,
        IMapper mapper,
        IDateTimeService dateTimeService,
        IApplicationUserManager userManager)
    {
        _context = context;
        _mapper = mapper;
        _dateTimeService = dateTimeService;
        _userManager = userManager;
    }

    private ICreateVisitorTargetService? _createVisitorTargetService;
    public ICreateVisitorTargetService CreateVisitorTargetService
    {
        get
        {
            return _createVisitorTargetService ??= new CreateVisitorTargetService(_context, _mapper, _dateTimeService, _userManager);
        }
    }

    private IUpdateVisitorTargetService? _updateVisitorTargetService;
    public IUpdateVisitorTargetService UpdateVisitorTargetService
    {
        get
        {
            return _updateVisitorTargetService ??= new UpdateVisitorTargetService(_context, _mapper, _dateTimeService, _userManager);
        }
    }

    private IDeleteVisitorTargetService? _deleteVisitorTargetService;
    public IDeleteVisitorTargetService DeleteVisitorTargetService
    {
        get
        {
            return _deleteVisitorTargetService ??= new DeleteVisitorTargetService(_context, _dateTimeService, _userManager, _mapper);
        }
    }
}