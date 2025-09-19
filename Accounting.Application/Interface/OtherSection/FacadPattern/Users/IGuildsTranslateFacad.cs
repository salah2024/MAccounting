using Accounting.Application.Interface.UserSection.GuildsTranslate.Commands.DeleteGuildsTranslate;
using Accounting.Application.Interface.UserSection.GuildsTranslate.Commands.InsertGuildsTranslate;
using Accounting.Application.Interface.UserSection.GuildsTranslate.Commands.UpdateGuildsTranslate;
using Accounting.Application.Interface.UserSection.GuildsTranslate.Queries.GetAllGuildsTranslate;
using Accounting.Application.Interface.UserSection.GuildsTranslate.Queries.GetAllLanguageForGuildsTranslate;
using Accounting.Application.Interface.UserSection.GuildsTranslate.Queries.GetGuildsTranslateWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface IGuildsTranslateFacad
{
    IInsertGuildsTranslateService insertGuildsTranslateService { get; }
    IUpdateGuildsTranslateService updateGuildsTranslateService { get; }
    IDeleteGuildsTranslateService deleteGuildsTranslateService { get; }
    IGetAllGuildsTranslateService getAllGuildsTranslateService { get; }
    IGetAllLanguageForGuildsTranslateService GetAllLanguageForGuildsTranslateService { get;}
    IGetGuildsTranslateWithIdService GetGuildsTranslateWithIdService { get;}

}