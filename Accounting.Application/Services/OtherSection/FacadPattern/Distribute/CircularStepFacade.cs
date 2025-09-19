using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DistributeSection.Circular.Queries.GetCircularDataForInsertCircularStep;
using Accounting.Application.Interface.DistributeSection.CircularStep.Commands.Insert;
using Accounting.Application.Interface.DistributeSection.CircularStep.Commands.Update;
using Accounting.Application.Interface.DistributeSection.CircularStep.Queries.GetAllCircularStep;
using Accounting.Application.Interface.DistributeSection.CircularStep.Queries.GetCircularStepWithId;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;
using Accounting.Application.Services.DistributeSection.Circular.Queries.GetCircularDataForInsertCircularStep;
using Accounting.Application.Services.DistributeSection.CircularStep.Commands.Insert;
using Accounting.Application.Services.DistributeSection.CircularStep.Commands.Update;
using Accounting.Application.Services.DistributeSection.CircularStep.Queries.GetAllCircularStep;
using Accounting.Application.Services.DistributeSection.CircularStep.Queries.GetCircularStepWithId;
using AutoMapper;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Distribute;

public class CircularStepFacade : ICircularStepFacade
{
    #region Constructor

    private readonly IMapper _mapper;
    private readonly IDataBaseContext _context;
    private readonly IApplicationUserManager _userManager;
    private readonly IDateTimeService _dateTimeService;

    #endregion

    public CircularStepFacade(
        IDataBaseContext context,
        IMapper mapper,
        IApplicationUserManager userManager,
        IDateTimeService dateTimeService)
    {
        _context = context;
        _mapper = mapper;
        _userManager = userManager;
        _dateTimeService = dateTimeService;
    }

    private IInsertCircularStepService? _insertCircularStepService;
    public IInsertCircularStepService InsertCircularStepService
    {
        get
        {
            return _insertCircularStepService ??= new InsertCircularStepService(_context, _userManager, _mapper, _dateTimeService);
        }
    }

    private IUpdateCircularStepService? _updateCircularStepService;
    public IUpdateCircularStepService UpdateCircularStepService
    {
        get
        {
            return _updateCircularStepService ??=
                new UpdateCircularStepService(_context, _dateTimeService, _userManager, _mapper);
        }
    }

    private IGetCircularDataForInsertCircularStepService? _getCircularDataForInsertCircularStepService;
    public IGetCircularDataForInsertCircularStepService GetCircularDataForInsertCircularStepService
    {
        get
        {
            return _getCircularDataForInsertCircularStepService ??= new GetCircularDataForInsertCircularStepService(_context, _mapper, _dateTimeService);
        }
    }

    private IGetAllCircularStepService? _getAllCircularStepService;
    public IGetAllCircularStepService getAllCircularStepService
    {
        get
        {
            return _getAllCircularStepService ??= new GetAllCircularStepService(_context);
        }
    }

    private IGetCircularStepWithIdService? _getCircularStepWithIdService;
    public IGetCircularStepWithIdService getCircularStepWithIdService
    {
        get
        {
            return _getCircularStepWithIdService ??= new GetCircularStepWithIdService(_context);
        }
    }
}