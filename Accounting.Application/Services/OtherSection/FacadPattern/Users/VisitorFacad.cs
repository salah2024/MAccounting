using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.UserSection.Visitor.Commands.ActiveDeActiveVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Commands.ChangeStatusLoginApp;
using Accounting.Application.Interface.UserSection.Visitor.Commands.DeleteMultipleVisitorByAdmin;
using Accounting.Application.Interface.UserSection.Visitor.Commands.DeleteVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Commands.DeleteVisitorMedia;
using Accounting.Application.Interface.UserSection.Visitor.Commands.InsertVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Commands.InsertVisitorGuilds;
using Accounting.Application.Interface.UserSection.Visitor.Commands.InsertVisitorInGroup;
using Accounting.Application.Interface.UserSection.Visitor.Commands.InsertVisitorMedia;
using Accounting.Application.Interface.UserSection.Visitor.Commands.UpdateVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Queries.CheckForVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllGuildsForVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllLanguageForVisitorInsert;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllRegisterCustomer;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllUserGroupForVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllVisitorForCombo;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllVisitorMedia;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetCountryForVisitorInsert;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetMediaTypeForVisitorMedia;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetRegisterByVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetSocialNumberTypeForUpdateVisitor;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorGroups;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorGuilds;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorMediaWithId;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorsInDictionary;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorWithId;
using Accounting.Application.Services.UserSection.Visitor.Commands.ChangeStatusLoginApp;
using Accounting.Application.Services.UserSection.Visitor.Commands.DeleteMultipleVisitorByAdmin;
using Accounting.Application.Services.UserSection.Visitor.Commands.DeleteVisitor;
using Accounting.Application.Services.UserSection.Visitor.Commands.DeleteVisitorMedia;
using Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitor;
using Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitorGuilds;
using Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitorInGroup;
using Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitorMedia;
using Accounting.Application.Services.UserSection.Visitor.Commands.UpdateVisitor;
using Accounting.Application.Services.UserSection.Visitor.Queries.CheckForVisitor;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllGuildsForVisitor;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllLanguageForVisitorInsert;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllRegisterCustomer;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllUserGroupForVisitor;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllVisitorForCombo;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllVisitorMedia;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetCountryForVisitorInsert;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetMediaTypeForVisitorMedia;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetRegisterByVisitor;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetSocialNumberTypeForUpdateVisitor;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorGroups;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorGuilds;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorMediaWithId;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorsInDictionary;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorWithId;
using Accounting.Application.Services.VisitorSection.Visitor.Commands.UpdateVisitor;
using Accounting.Application.Services.VisitorSection.Visitor.Queries.GetAllVisitors;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class VisitorFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService, IAppLogService appLogService) : IVisitorFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IAppLogService _appLogService = appLogService;

    private IInsertVisitorService _insertVisitorService;

    public IInsertVisitorService insertVisitorService
    {
        get { return _insertVisitorService ?? new InsertVisitorService(_context, _appLogService); }
    }

    private IUpdateVisitorService _updateVisitorService;

    public IUpdateVisitorService updateVisitorService
    {
        get { return _updateVisitorService ?? new UpdateVisitorService(_context, _appLogService); }
    }

    private IDeleteVisitorService _deleteVisitorService;

    public IDeleteVisitorService deleteVisitorService
    {
        get { return _deleteVisitorService ?? new DeleteVisitorService(_context, _httpContextAccessor, _dateTimeService); }
    }

    private IInsertVisitorInGroupService _insertVisitorInGroupService;

    public IInsertVisitorInGroupService insertVisitorInGroupService
    {
        get { return _insertVisitorInGroupService ?? new InsertVisitorInGroupService(_context, _appLogService); }
    }

    private IGetCountryForVisitorInsertService _getCountryForVisitorInsertService;

    public IGetCountryForVisitorInsertService getCountryForVisitorInsertService
    {
        get
        {
            return _getCountryForVisitorInsertService ??
                   new GetCountryForVisitorInsertService(_context, _appLogService);
        }
    }

    private IGetAllLanguageForVisitorInsertService _getAllLanguageForVisitorInsertService;

    public IGetAllLanguageForVisitorInsertService getAllLanguageForVisitorInsertService
    {
        get
        {
            return _getAllLanguageForVisitorInsertService ??
                   new GetAllLanguageForVisitorInsertService(_context, _appLogService);
        }
    }

    private IGetVisitorWithIdService _getVisitorWithIdService;

    public IGetVisitorWithIdService getVisitorWithIdService
    {
        get { return _getVisitorWithIdService ?? new GetVisitorWithIdService(_context, _appLogService); }
    }

    private IGetVisitorGroupsService _getVisitorGroupsService;

    public IGetVisitorGroupsService getVisitorGroupsService
    {
        get { return _getVisitorGroupsService ?? new GetVisitorGroupsService(_context, _appLogService); }
    }

    private IGetAllVisitorService _getAllVisitorService;

    public IGetAllVisitorService getAllVisitorService
    {
        get { return _getAllVisitorService ?? new GetAllVisitorService(_context, _appLogService); }
    }

    private IInsertVisitorGuildsService _insertVisitorGuildsService;

    public IInsertVisitorGuildsService insertVisitorGuildsService
    {
        get { return _insertVisitorGuildsService ?? new InsertVisitorGuildsService(_context, _appLogService); }
    }

    private IGetVisitorGuildsService _getVisitorGuildsService;

    public IGetVisitorGuildsService getVisitorGuildsService
    {
        get { return _getVisitorGuildsService ?? new GetVisitorGuildsService(_context, _appLogService); }
    }

    private IGetAllGuildsForVisitorService _getAllGuildsForVisitorService;

    public IGetAllGuildsForVisitorService getAllGuildsForVisitorService
    {
        get { return _getAllGuildsForVisitorService ?? new GetAllGuildsForVisitorService(_context, _appLogService); }
    }

    private IGetAllUserGroupForVisitorService _getAllUserGroupForVisitorService;

    public IGetAllUserGroupForVisitorService getAllUserGroupForVisitorService
    {
        get
        {
            return _getAllUserGroupForVisitorService ?? new GetAllUserGroupForVisitorService(_context, _appLogService);
        }
    }

    private IActiveDeActiveVisitorService _activeDeActiveVisitorService;

    public IActiveDeActiveVisitorService activeDeActiveVisitorService
    {
        get { return _activeDeActiveVisitorService ?? new ActiveDeActiveVisitorService(_context, _appLogService); }
    }

    private IGetAllVisitorMediaService _getAllVisitorMediaService;

    public IGetAllVisitorMediaService getAllVisitorMediaService
    {
        get { return _getAllVisitorMediaService ?? new GetAllVisitorMediaService(_context, _appLogService); }
    }

    private IDeleteVisitorMediaService _deleteVisitorMediaService;

    public IDeleteVisitorMediaService deleteVisitorMediaService
    {
        get { return _deleteVisitorMediaService ?? new DeleteVisitorMediaService(_context, _appLogService); }
    }

    private IInsertVisitorMediaService _insertVisitorMediaService;

    public IInsertVisitorMediaService insertVisitorMediaService
    {
        get { return _insertVisitorMediaService ?? new InsertVisitorMediaService(_context, _appLogService); }
    }

    private IGetMediaTypeForVisitorMediaService _getMediaTypeForVisitorMediaService;

    public IGetMediaTypeForVisitorMediaService getMediaTypeForVisitorMediaService
    {
        get
        {
            return _getMediaTypeForVisitorMediaService ??
                   new GetMediaTypeForVisitorMediaService(_context, _appLogService);
        }
    }

    private IGetVisitorMediaWithIdService _getVisitorMediaWithIdService;

    public IGetVisitorMediaWithIdService getVisitorMediaWithIdService
    {
        get { return _getVisitorMediaWithIdService ?? new GetVisitorMediaWithIdService(_context, _appLogService); }
    }

    private IGetSocialNumberTypeForUpdateVisitorService _getSocialNumberTypeForUpdateVisitorService;

    public IGetSocialNumberTypeForUpdateVisitorService getSocialNumberTypeForUpdateVisitorService
    {
        get
        {
            return _getSocialNumberTypeForUpdateVisitorService ??
                   new GetSocialNumberTypeForUpdateVisitorService(_context, _appLogService);
        }
    }

    private IGetRegisterByVisitorService _registerByVisitorService;

    public IGetRegisterByVisitorService registerByVisitorService
    {
        get
        {
            return _registerByVisitorService =
                _registerByVisitorService ?? new GetRegisterByVisitorService(_context);
        }

    }

    private IDeleteMultipleVisitorByAdminService _deleteMultipleVisitorByAdminService;

    public IDeleteMultipleVisitorByAdminService deleteMultipleVisitorByAdminService
    {
        get
        {
            return _deleteMultipleVisitorByAdminService = _deleteMultipleVisitorByAdminService ??
                                                          new DeleteMultipleVisitorByAdminService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllRegisterCustomerService _getAllRegisterCustomerService;

    public IGetAllRegisterCustomerService getAllRegisterCustomerService
    {
        get
        {
            return _getAllRegisterCustomerService =
                _getAllRegisterCustomerService ?? new GetAllRegisterCustomerService(_context);
        }
    }

    private IGetAllVisitorForComboService? _getAllVisitorForComboService;

    public IGetAllVisitorForComboService GetAllVisitorForComboService
    {
        get { return _getAllVisitorForComboService ??= new GetAllVisitorForComboService(_context); }
    }

    IChangeStatusLoginAppService _changeStatusLoginAppService;

    public IChangeStatusLoginAppService changeStatusLoginAppService
    {
        get
        {
            return _changeStatusLoginAppService =
                _changeStatusLoginAppService ?? new ChangeStatusLoginAppService(_context);
        }
    }

    private IGetVisitorsInDictionaryService? _getVisitorsInDictionaryService;
    public IGetVisitorsInDictionaryService GetVisitorsInDictionaryService => _getVisitorsInDictionaryService ??= new GetVisitorsInDictionaryService(_context);

    private IGetVisitorFullName? _getVisitorFullName;
    public IGetVisitorFullName GetVisitorFullName => _getVisitorFullName ??= new GetVisitorFullName(_context);
}