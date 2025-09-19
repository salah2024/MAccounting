using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.BaseInfo;

public class FieldsForFilterFacad : IFieldsForFilterFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public FieldsForFilterFacad(IDataBaseContext context, IAppLogService _appLogService)
    {
        _context = context;
        this._appLogService = _appLogService;
    }

    private IGetAllWithObjectNameService _getAllWithObjectNameService;
    public IGetAllWithObjectNameService getAllWithObjectNameService
    {
        get
        {
            return _getAllWithObjectNameService = _getAllWithObjectNameService ?? new GetAllWithObjectNameService(_context, _appLogService);
        }
    }
}