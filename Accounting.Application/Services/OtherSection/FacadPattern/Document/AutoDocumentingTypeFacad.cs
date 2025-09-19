using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Commands.InsertAutoDoc;
using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDoc;
using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDocByFilterService;
using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllAutoDocumentingType;
using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllSellFactorForAutoDoc;
using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllUsersWithUserGroupForAutoDoc;
using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetLastDocumentNumber;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Document;
using Accounting.Application.Services.DocumentSection.AutoDocumenting.Commands.InsertAutoDoc;
using Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDoc;
using Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDocByFilter;
using Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllAutoDocumentingType;
using Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllSellFactorForAutoDoc;
using Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllUsersWithUserGroupForAutoDoc;
using Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetLastDocumentNumber;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Document;

public class AutoDocumentingTypeFacad : IAutoDocumentingTypeFacad
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;

    public AutoDocumentingTypeFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }

    private IGetAllAutoDocumentingTypeService _getAllAutoDocumentingTypeService;
    public IGetAllAutoDocumentingTypeService getAllAutoDocumentingTypeService
    {
        get
        {
            return _getAllAutoDocumentingTypeService = _getAllAutoDocumentingTypeService ?? new GetAllAutoDocumentingTypeService(_context, _httpContextAccessor);
        }
    }

    private IGetAllAccountingHeadForAutoDocByFilterService _getAllAccountingHeadForAutoDocByFilterService;
    public IGetAllAccountingHeadForAutoDocByFilterService getAllAccountingHeadForAutoDocByFilterService
    {
        get
        {
            return _getAllAccountingHeadForAutoDocByFilterService = _getAllAccountingHeadForAutoDocByFilterService ?? new GetAllAccountingHeadForAutoDocByFilterService(_context, _httpContextAccessor);
        }
    }

    private IGetAllAccountingHeadForAutoDocService _getAllAccountingHeadForAutoDocService;
    public IGetAllAccountingHeadForAutoDocService getAllAccountingHeadForAutoDocService
    {
        get
        {
            return _getAllAccountingHeadForAutoDocService = _getAllAccountingHeadForAutoDocService ?? new GetAllAccountingHeadForAutoDocService(_context, _httpContextAccessor);
        }
    }

    private IInsertAutoDocService _insertAutoDocService;
    public IInsertAutoDocService insertAutoDocService
    {
        get
        {
            return _insertAutoDocService = _insertAutoDocService ?? new InsertAutoDocService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllSellFactorForAutoDocService _getAllSellFactorForAutoDocService;
    public IGetAllSellFactorForAutoDocService getAllSellFactorForAutoDocService
    {
        get
        {
            return _getAllSellFactorForAutoDocService = _getAllSellFactorForAutoDocService ?? new GetAllSellFactorForAutoDocService(_context, _httpContextAccessor);
        }
    }

    private IGetLastDocumentNumberService _getLastDocumentNumberService;
    public IGetLastDocumentNumberService getLastDocumentNumberService
    {
        get
        {
            return _getLastDocumentNumberService = _getLastDocumentNumberService ?? new GetLastDocumentNumberService(_context,_httpContextAccessor);
        }
    }

    private IGetAllUsersWithUserGroupForAutoDocService _getAllUsersWithUserGroupForAutoDocService;
    public IGetAllUsersWithUserGroupForAutoDocService getAllUsersWithUserGroupForAutoDocService
    {
        get
        {
            return _getAllUsersWithUserGroupForAutoDocService = _getAllUsersWithUserGroupForAutoDocService ?? new GetAllUsersWithUserGroupForAutoDocService(_context);
        }
    }
}
