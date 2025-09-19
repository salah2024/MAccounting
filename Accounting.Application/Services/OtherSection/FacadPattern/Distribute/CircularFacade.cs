using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DistributeSection.Circular.Commands.ActiveDeactiveCircular;
using Accounting.Application.Interface.DistributeSection.Circular.Commands.DeleteCircular;
using Accounting.Application.Interface.DistributeSection.Circular.Commands.InsertCircular;
using Accounting.Application.Interface.DistributeSection.Circular.Queries.GetAllCircular;
using Accounting.Application.Interface.DistributeSection.Circular.Queries.GetCircularWithId;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;
using Accounting.Application.Services.DistributeSection.Circular.Commands.ActiveDeactiveCircular;
using Accounting.Application.Services.DistributeSection.Circular.Commands.DeleteCircular;
using Accounting.Application.Services.DistributeSection.Circular.Commands.InsertCircular;
using Accounting.Application.Services.DistributeSection.Circular.Queries.GetAllCircular;
using Accounting.Application.Services.DistributeSection.Circular.Queries.GetCircularWithId;
using AutoMapper;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Distribute;

public class CircularFacade : ICircularFacade
{
    #region Constructor

    private readonly IMapper _mapper;
    private readonly IDataBaseContext _context;
    private readonly IApplicationUserManager _userManager;
    private readonly IDateTimeService _dateTimeService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    #endregion

    public CircularFacade(
        IDataBaseContext context,
        IMapper mapper,
        IApplicationUserManager userManager,
        IDateTimeService dateTimeService,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _mapper = mapper;
        _userManager = userManager;
        _dateTimeService = dateTimeService;
        _httpContextAccessor = httpContextAccessor;
    }

    private IInsertCircularService? _insertCircularService;
    public IInsertCircularService InsertCircularService
    {
        get
        {
            return _insertCircularService ??= new InsertCircularService(_context, _userManager, _mapper, _dateTimeService);
        }
    }


    private IGetAllCircularService? _getAllCircularService;
    public IGetAllCircularService GetAllCircularService
    {
        get
        {
            return _getAllCircularService ??= new GetAllCircularService(_context);
        }
    }


    private IGetCircularWithIdService? _getCircularWithIdService;
    public IGetCircularWithIdService GetCircularWithIdService
    {
        get
        {
            return _getCircularWithIdService ??= new GetCircularWithIdService(_context);
        }
    }


    private IActiveDeactiveCircularService? _activeDeactiveCircularService;
    public IActiveDeactiveCircularService ActiveDeactiveCircularService
    {
        get
        {
            return _activeDeactiveCircularService ??= new ActiveDeactiveCircularService(_context);
        }
    }

    private IDeleteCircularService? _deleteCircularService;
    public IDeleteCircularService DeleteCircularService
    {
        get
        {
            return _deleteCircularService ??= new DeleteCircularService(_context, _dateTimeService, _httpContextAccessor);
        }
    }
}