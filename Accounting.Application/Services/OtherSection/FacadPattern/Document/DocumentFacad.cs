using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.Documents.Commands.DeleteDocument;
using Accounting.Application.Interface.DocumentSection.Documents.Commands.InsertNewDocument;
using Accounting.Application.Interface.DocumentSection.Documents.Commands.UpdateDocument;
using Accounting.Application.Interface.DocumentSection.Documents.Queries.GetAllDocument;
using Accounting.Application.Interface.DocumentSection.Documents.Queries.GetDocumentWithId;
using Accounting.Application.Services.DocumentSection.Documents.Commands.DeleteDocument;
using Accounting.Application.Services.DocumentSection.Documents.Commands.InsertNewDocument;
using Accounting.Application.Services.DocumentSection.Documents.Commands.UpdateDocument;
using Accounting.Application.Services.DocumentSection.Documents.Queries.GetAllDocument;
using Accounting.Application.Services.DocumentSection.Documents.Queries.GetDocumentWithId;
using DbLogger.Core.Application;
using Accounting.Application.Interface.OtherSection.FacadPattern.Document;
using Accounting.Application.Interface.DocumentSection.Document.Queries.GetDocumentCurrencyType;
using Accounting.Application.Services.DocumentSection.Document.Queries.GetDocumentCurrencyType;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Services.DocumentSection.Documents.Queries.GetDocumentWithDocumentId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Document;

public class DocumentFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDocumentFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IAppLogService _appLogService = appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private IInsertNewDocumentService _insertNewDocumentService;
    public IInsertNewDocumentService insertNewDocumentService
    {
        get
        {
            return _insertNewDocumentService = _insertNewDocumentService ?? new InsertNewDocumentService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IUpdateDocumentService _updateDocumentService;
    public IUpdateDocumentService updateDocumentService
    {
        get
        {
            return _updateDocumentService = _updateDocumentService ?? new UpdateDocumentService(_context, _dateTimeService, _httpContextAccessor);
        }
    }

    private IDeleteDocumentService _deleteDocumentService;
    public IDeleteDocumentService deleteDocumentService
    {
        get
        {
            return _deleteDocumentService = _deleteDocumentService ?? new DeleteDocumentService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetDocumentWithIdService _getDocumentWithIdService;
    public IGetDocumentWithIdService getDocumentWithIdService
    {
        get
        {
            return _getDocumentWithIdService = _getDocumentWithIdService ?? new GetDocumentWithIdService(_context);
        }
    }

    private IGetAllDocumentService _getAllDocumentService;
    public IGetAllDocumentService getAllDocumentService
    {
        get
        {
            return _getAllDocumentService = _getAllDocumentService ?? new GetAllDocumentService(_context, _httpContextAccessor);
        }
    }

    private IGetDocumentWithDocumentIdService _getDocumentWithDocumentIdService;
    public IGetDocumentWithDocumentIdService getDocumentWithDocumentIdService
    {
        get
        {
            return _getDocumentWithDocumentIdService = _getDocumentWithDocumentIdService ?? new GetDocumentWithDocumentIdService(_context, _httpContextAccessor);
        }
    }

    private IGetDocumentCurrencyTypeService _getDocumentCurrencyTypeService;
    public IGetDocumentCurrencyTypeService getDocumentCurrencyTypeService
    {
        get
        {
            return _getDocumentCurrencyTypeService = _getDocumentCurrencyTypeService ?? new GetDocumentCurrencyTypeService(_context);
        }
    }
}