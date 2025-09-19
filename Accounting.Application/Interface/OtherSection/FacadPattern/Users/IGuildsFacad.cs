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

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface IGuildsFacad
{
    IInsertNewGuildsService insertNewGuildsService { get; }
    IGetAllGuildsService getAllGuildsService { get; }
    IUpdateGuildsService updateGuildsService { get; }
    IDeleteGuildsService deleteGuildsService { get; }
    IGetGuildsWithIdService getGuildsWithIdService { get; }
    IViewGuildsDetailsService viewGuildsDetailsService { get; }
    IGetAllGuildsForCheckBoxService getAllGuildsForCheckBoxService { get; }
    IGetAllGuildsForComboService GetAllGuildsForComboService { get; }
    IInsertGuildMediaService insertGuildMediaService { get; }
    IGetAllGuildMediaService getAllGuildMediaService { get; }
    IGetMediaTypeForGuildMediaService getMediaTypeForGuildMediaService { get; }
    IGetGuildMediaWithIdService getGuildMediaWithIdService { get; }
    IGetAllGuildsForStoreService getAllGuildsForStoreService { get; }
    IGetAllGuildsWithLanguageIdService GetAllGuildsWithLanguageIdService { get; }
}