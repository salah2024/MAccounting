using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.Store.Guild.Queries;
using Accounting.Application.Interface.UserSection.Guilds.Commands.DeleteGuilds;
using Accounting.Application.Interface.UserSection.Guilds.Commands.InsertGuildMedia;
using Accounting.Application.Interface.UserSection.Guilds.Commands.InsertNewGuilds;
using Accounting.Application.Interface.UserSection.Guilds.Commands.UpdateGuilds;
using Accounting.Application.Interface.UserSection.Guilds.Queries.GetAllGuildMedia;
using Accounting.Application.Interface.UserSection.Guilds.Queries.GetAllGuilds;
using Accounting.Application.Interface.UserSection.Guilds.Queries.GetAllGuildsForCheckBox;
using Accounting.Application.Interface.UserSection.Guilds.Queries.GetAllGuildsForCombo;
using Accounting.Application.Interface.UserSection.Guilds.Queries.GetAllGuildsWithLanguageId;
using Accounting.Application.Interface.UserSection.Guilds.Queries.GetGuildMediaWithId;
using Accounting.Application.Interface.UserSection.Guilds.Queries.GetGuildsWithId;
using Accounting.Application.Interface.UserSection.Guilds.Queries.GetMediaTypeForGuildMedia;
using Accounting.Application.Interface.UserSection.Guilds.Queries.ViewGuildsDetails;
using Accounting.Application.Services.Store.Guild.Queries.GetAllGuildsForStore;
using Accounting.Application.Services.UserSection.Guild.Commands.InsertGuildMedia;
using Accounting.Application.Services.UserSection.Guild.Queries.GetAllGuildMedia;
using Accounting.Application.Services.UserSection.Guilds.Commands.DeleteGuilds;
using Accounting.Application.Services.UserSection.Guilds.Commands.InsertNewGuilds;
using Accounting.Application.Services.UserSection.Guilds.Commands.UpdateGuilds;
using Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuilds;
using Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuildsForCheckBox;
using Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuildsForCombo;
using Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuildsWithLanguageId;
using Accounting.Application.Services.UserSection.Guilds.Queries.GetGuildMediaWithId;
using Accounting.Application.Services.UserSection.Guilds.Queries.GetGuildsWithId;
using Accounting.Application.Services.UserSection.Guilds.Queries.GetMediaTypeForGuildMedia;
using Accounting.Application.Services.UserSection.Guilds.Queries.ViewGuildsDetails;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class GuildsFacad : IGuildsFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public GuildsFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
    }
    private IGetAllGuildsService _getAllGuildsService;
    public IGetAllGuildsService getAllGuildsService
    {
        get
        {
            return _getAllGuildsService = _getAllGuildsService ?? new GetAllGuildsService(_context, _httpContextAccessor);
        }
    }
    private IInsertNewGuildsService _insertNewGuildsService;
    public IInsertNewGuildsService insertNewGuildsService
    {
        get
        {
            return _insertNewGuildsService = _insertNewGuildsService ?? new InsertNewGuildsService(_context, _appLogService);
        }
    }
    private IUpdateGuildsService _updateGuildsService;
    public IUpdateGuildsService updateGuildsService
    {
        get
        {
            return _updateGuildsService = _updateGuildsService ?? new UpdateGuildsService(_context, _appLogService);
        }
    }

    private IDeleteGuildsService _deleteGuildsService;
    public IDeleteGuildsService deleteGuildsService
    {
        get
        {
            return _deleteGuildsService = _deleteGuildsService ?? new DeleteGuildsService(_context, _appLogService);
        }
    }

    private IGetGuildsWithIdService _getGuildsWithIdService;
    public IGetGuildsWithIdService getGuildsWithIdService
    {
        get
        {
            return _getGuildsWithIdService = _getGuildsWithIdService ?? new GetGuildsWithIdService(_context);
        }
    }

    private IViewGuildsDetailsService _viewGuildsDetailsService;
    public IViewGuildsDetailsService viewGuildsDetailsService
    {
        get
        {
            return _viewGuildsDetailsService = _viewGuildsDetailsService ?? new ViewGuildsDetailsService(_context, _appLogService);
        }
    }

    private IGetAllGuildsForCheckBoxService _getAllGuildsForCheckBoxService;
    public IGetAllGuildsForCheckBoxService getAllGuildsForCheckBoxService
    {
        get
        {
            return _getAllGuildsForCheckBoxService = _getAllGuildsForCheckBoxService ?? new GetAllGuildsForCheckBoxService(_context, _appLogService);
        }
    }

    private IGetAllGuildsForComboService? _getAllGuildsForComboService;
    public IGetAllGuildsForComboService GetAllGuildsForComboService
    {
        get
        {
            return _getAllGuildsForComboService ??= new GetAllGuildsForComboService(_context, _httpContextAccessor);
        }
    }

    private IInsertGuildMediaService? _insertGuildMediaService;
    public IInsertGuildMediaService insertGuildMediaService
    {
        get
        {
            return _insertGuildMediaService ??= new InsertGuildMediaService(_context);
        }
    }

    private IGetAllGuildMediaService? _getAllGuildMediaService;
    public IGetAllGuildMediaService getAllGuildMediaService
    {
        get
        {
            return _getAllGuildMediaService ??= new GetAllGuildMediaService(_context);
        }
    }

    private IGetMediaTypeForGuildMediaService? _getMediaTypeForGuildMediaService;
    public IGetMediaTypeForGuildMediaService getMediaTypeForGuildMediaService
    {
        get
        {
            return _getMediaTypeForGuildMediaService ??= new GetMediaTypeForGuildMediaService(_context);
        }
    }

    private IGetGuildMediaWithIdService? _getGuildMediaWithIdService;
    public IGetGuildMediaWithIdService getGuildMediaWithIdService
    {
        get
        {
            return _getGuildMediaWithIdService ??= new GetGuildMediaWithIdService(_context);
        }
    }

    private IGetAllGuildsForStoreService? _getAllGuildsForStoreService;
    public IGetAllGuildsForStoreService getAllGuildsForStoreService
    {
        get
        {
            return _getAllGuildsForStoreService ??= new GetAllGuildsForStoreService(_context);
        }
    }

    private IGetAllGuildsWithLanguageIdService? _getAllGuildsWithLanguageIdService;
    public IGetAllGuildsWithLanguageIdService GetAllGuildsWithLanguageIdService => _getAllGuildsWithLanguageIdService ??= new GetAllGuildsWithLanguageIdService(_context);
}