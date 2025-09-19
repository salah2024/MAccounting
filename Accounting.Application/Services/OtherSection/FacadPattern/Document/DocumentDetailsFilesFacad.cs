using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Commands.DeleteDocumentDetailsFiles;
using Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Commands.InsertNewDocumentDetailsFiles;
using Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Queries.GetAllDocumentDetailsFiles;
using Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Queries.GetDocumentDetailsFilesWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Document;
using Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Commands.DeleteDocumentDetailsFiles;
using Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Commands.InsertNewDocumentDetailsFiles;
using Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Queries.GetAllDocumentDetailsFiles;
using Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Queries.GetDocumentDetailsFilesWithId;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Document;

public class DocumentDetailsFilesFacad : IDocumentDetailsFilesFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    public DocumentDetailsFilesFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }

    private IInsertNewDocumentDetailsFilesService _insertNewDocumentDetailsFilesService;
    public IInsertNewDocumentDetailsFilesService insertNewDocumentDetailsFilesService
    {
        get
        {
            return _insertNewDocumentDetailsFilesService = _insertNewDocumentDetailsFilesService ?? new InsertNewDocumentDetailsFilesService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    private IGetAllDocumentDetailsFilesService _getAllDocumentDetailsFilesService;
    public IGetAllDocumentDetailsFilesService getAllDocumentDetailsFilesService
    {
        get
        {
            return _getAllDocumentDetailsFilesService = _getAllDocumentDetailsFilesService ?? new GetAllDocumentDetailsFilesService(_context);
        }
    }

    private IGetDocumentDetailsFilesWithIdService _getDocumentDetailsFilesWithIdService;
    public IGetDocumentDetailsFilesWithIdService getDocumentDetailsFilesWithIdService
    {
        get
        {
            return _getDocumentDetailsFilesWithIdService = _getDocumentDetailsFilesWithIdService ?? new GetDocumentDetailsFilesWithIdService(_context);
        }
    }

    private IDeleteDocumentDetailsFilesService _deleteDocumentDetailsFilesService;
    public IDeleteDocumentDetailsFilesService deleteDocumentDetailsFilesService
    {
        get
        {
            return _deleteDocumentDetailsFilesService = _deleteDocumentDetailsFilesService ?? new DeleteDocumentDetailsFilesService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    //private IUpdateDocumentDetailsFilesService _updateDocumentDetailsFilesService;
    //public IUpdateDocumentDetailsFilesService updateDocumentDetailsFilesService
    //{
    //    get
    //    {
    //        return _updateDocumentDetailsFilesService = _updateDocumentDetailsFilesService ?? new UpdateDocumentDetailsFilesService(_context, _appLogService);
    //    }
    //}
}