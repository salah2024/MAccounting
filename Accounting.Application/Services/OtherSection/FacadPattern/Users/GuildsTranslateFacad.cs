using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.UserSection.GuildsTranslate.Commands.DeleteGuildsTranslate;
using Accounting.Application.Interface.UserSection.GuildsTranslate.Commands.InsertGuildsTranslate;
using Accounting.Application.Interface.UserSection.GuildsTranslate.Commands.UpdateGuildsTranslate;
using Accounting.Application.Interface.UserSection.GuildsTranslate.Queries.GetAllGuildsTranslate;
using Accounting.Application.Interface.UserSection.GuildsTranslate.Queries.GetAllLanguageForGuildsTranslate;
using Accounting.Application.Interface.UserSection.GuildsTranslate.Queries.GetGuildsTranslateWithId;
using Accounting.Application.Services.UserSection.GuildsTranslate.Commands.InsertGuildsTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.UserSection.GuildsTranslate.Commands.DeleteGuildsTranslate;
using Accounting.Application.Services.UserSection.GuildsTranslate.Commands.UpdateGuildsTranslate;
using Accounting.Application.Services.UserSection.GuildsTranslate.Queries.GetAllGuildsTranslate;
using Accounting.Application.Services.UserSection.GuildsTranslate.Queries.GetAllLanguageFotGuildsTranslate;
using Accounting.Application.Services.UserSection.GuildsTranslate.Queries.GetGuildsTranslateWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users;

public class GuildsTranslateFacad: IGuildsTranslateFacad
{


    private readonly IDataBaseContext _context;

    public GuildsTranslateFacad(IDataBaseContext context)
    {
        _context = context;
            
    }
    private IInsertGuildsTranslateService _insertGuildsTranslateService;

    public IInsertGuildsTranslateService insertGuildsTranslateService
    {
        get
        {
            return _insertGuildsTranslateService =
                _insertGuildsTranslateService ?? new InsertGuildsTranslateService(_context);
        }

    }

    private IUpdateGuildsTranslateService _updateGuildsTranslateService;

    public IUpdateGuildsTranslateService updateGuildsTranslateService
    {
        get
        {
            return _updateGuildsTranslateService =
                _updateGuildsTranslateService ?? new UpdateGuildsTranslateService(_context);
        }
    }

    private IDeleteGuildsTranslateService _deleteGuildsTranslateService;

    public IDeleteGuildsTranslateService deleteGuildsTranslateService
    {
        get
        {
            return _deleteGuildsTranslateService =
                _deleteGuildsTranslateService ?? new DeleteGuildsTranslateService(_context);
        }
    }

    private IGetAllGuildsTranslateService _getAllGuildsTranslateService;

    public IGetAllGuildsTranslateService getAllGuildsTranslateService
    {
        get
        {
            return _getAllGuildsTranslateService =
                _getAllGuildsTranslateService ?? new GetAllGuildsTranslateService(_context);
        }
    }

    private IGetAllLanguageForGuildsTranslateService _GetAllLanguageForGuildsTranslateService;

    public IGetAllLanguageForGuildsTranslateService GetAllLanguageForGuildsTranslateService
    {
        get
        {
            return _GetAllLanguageForGuildsTranslateService = _GetAllLanguageForGuildsTranslateService ??
                                                              new GetAllLanguageFotGuildsTranslateService(_context);

        }
    }

    private IGetGuildsTranslateWithIdService _GetGuildsTranslateWithIdService;

    public IGetGuildsTranslateWithIdService GetGuildsTranslateWithIdService
    {
        get
        {
            return _GetGuildsTranslateWithIdService =
                _GetGuildsTranslateWithIdService ?? new GetGuildsTranslateWithIdService(_context);
        }
    }
}