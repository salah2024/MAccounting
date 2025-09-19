using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Commands.DeleteDocumentDetails;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Commands.UpdateDocumentDetails;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.InsertNewDocumentDetails;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.GetAllAccountingHeadForDocumentDetails;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.GetAllDocumentDetails;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.GetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetails;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.GetDocumentDetailsWithId;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.GetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetails;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.SearchInAccountingHeadWithCodeForDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Commands.DeleteDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Commands.InsertDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Commands.UpdateDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllAccountingHeadForDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetDocumentDetailsWithId;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.SearchInAccountingHeadWithCodeForDocumentDetails;
using DbLogger.Core.Application;
using Accounting.Application.Interface.OtherSection.FacadPattern.Document;
using Accounting.Application.Interface.DocumentDetailsSection.DocumentDetails.Queries.GetDocumentDetailsCurrencyType;
using Accounting.Application.Services.DocumentDetailsSection.DocumentDetails.Queries.GetDocumentDetailsCurrencyType;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.DateTimeSection;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Document;

public class DocumentDetailsFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDocumentDetailsFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IAppLogService _appLogService = appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    private IInsertNewDocumentDetailsService _insertNewDocumentDetailsService;
    public IInsertNewDocumentDetailsService insertNewDocumentDetailsService
    {
        get
        {
            return _insertNewDocumentDetailsService = _insertNewDocumentDetailsService ??
                new InsertNewDocumentDetailsService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IUpdateDocumentDetailsService _updateDocumentDetailsService;
    public IUpdateDocumentDetailsService updateDocumentDetailsService
    {
        get
        {
            return _updateDocumentDetailsService = _updateDocumentDetailsService ?? new UpdateDocumentDetailsService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IDeleteDocumentDetailsService _deleteDocumentDetailsService;
    public IDeleteDocumentDetailsService deleteDocumentDetailsService
    {
        get
        {
            return _deleteDocumentDetailsService = _deleteDocumentDetailsService ?? new DeleteDocumentDetailsService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllDocumentDetailsService _getAllDocumentDetailsService;
    public IGetAllDocumentDetailsService getAllDocumentDetailsService
    {
        get
        {
            return _getAllDocumentDetailsService = _getAllDocumentDetailsService ?? new GetAllDocumentDetailsService(_context);
        }
    }

    private IGetDocumentDetailsWithIdService _getDocumentDetailsWithIdService;
    public IGetDocumentDetailsWithIdService getDocumentDetailsWithIdService
    {
        get
        {
            return _getDocumentDetailsWithIdService = _getDocumentDetailsWithIdService ?? new GetDocumentDetailsWithIdService(_context, _appLogService);
        }
    }

    private IGetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsService _getSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsService;
    public IGetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsService getSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsService
    {
        get
        {
            return _getSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsService = _getSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsService
                ?? new GetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsService(_context, _appLogService);
        }
    }

    private IGetAllAccountingHeadForDocumentDetailsService _getAllAccountingHeadForDocumentDetailsService;
    public IGetAllAccountingHeadForDocumentDetailsService getAllAccountingHeadForDocumentDetailsService
    {
        get
        {
            return _getAllAccountingHeadForDocumentDetailsService = _getAllAccountingHeadForDocumentDetailsService
                                                                    ?? new GetAllAccountingHeadForDocumentDetailsService(_context, _httpContextAccessor);
        }
    }

    private ISearchInAccountingHeadWithCodeForDocumentDetailsService _searchInAccountingHeadWithCodeForDocumentDetailsService;
    public ISearchInAccountingHeadWithCodeForDocumentDetailsService searchInAccountingHeadWithCodeForDocumentDetailsService
    {
        get
        {
            return _searchInAccountingHeadWithCodeForDocumentDetailsService = _searchInAccountingHeadWithCodeForDocumentDetailsService
                                                                              ?? new SearchInAccountingHeadWithCodeForDocumentDetailsService(_context, _appLogService);
        }
    }

    private IGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsService _getAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsService;
    public IGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsService getAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsService
    {
        get
        {
            return _getAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsService = _getAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsService
                ?? new GetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsService(_context);
        }
    }

    private IGetDocumentDetailsCurrencyTypeService _getDocumentDetailsCurrencyTypeService;
    public IGetDocumentDetailsCurrencyTypeService getDocumentDetailsCurrencyTypeService
    {
        get
        {
            return _getDocumentDetailsCurrencyTypeService = _getDocumentDetailsCurrencyTypeService
                ?? new GetDocumentDetailsCurrencyTypeService(_context,_httpContextAccessor);
        }
    }
}