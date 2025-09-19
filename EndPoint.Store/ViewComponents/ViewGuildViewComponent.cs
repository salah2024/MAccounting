using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.Store.Guild.Queries.GetAllGuildsForStore;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EndPoint.Store.ViewComponents;

public class ViewGuildViewComponent(IGuildsFacad guildsFacad) :ViewComponent
{
    private readonly IGuildsFacad _guildsFacad= guildsFacad;
   
    public IViewComponentResult Invoke(AllGuildForStoreDto Request)
    {
        string? strUserId = User.Identity.GetUserClaimValue(ClaimTypes.NameIdentifier);
        Guid? UserId = null;
        if (strUserId != null)
            UserId = Guid.Parse(strUserId);
        Request.UserId = UserId;
        var Result = _guildsFacad.getAllGuildsForStoreService.GetAllGuildForStore(Request);
        List<ResultGetAllGuildForStoreDto> lstGuilds = new List<ResultGetAllGuildForStoreDto>();
        if (Result.IsSuccess)
        {
            lstGuilds = Result.Data;
        }
        return View("", lstGuilds);
    }
}
