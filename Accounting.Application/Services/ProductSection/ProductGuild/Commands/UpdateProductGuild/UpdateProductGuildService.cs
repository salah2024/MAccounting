using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductGuild.Commands.UpdateProductGuild;
using Accounting.Application.Services.ProductSection.ProductGuild.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Product;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.ProductSection.ProductGuild.Commands.UpdateProductGuild;

public class UpdateProductGuildService: IUpdateProductGuildService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UpdateProductGuildService(
        IDataBaseContext context,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    public ResultDto UpdateProductGuild(UpdateProductGuildFrm request)
    {
        List<clsProductGuild> ProductGuild = _context.ProductGuilds
            .Where(x => x.ProductId == request.ProductId)
            .ToList();
        foreach (var item in ProductGuild)
        {
            item.IsDeleted = true;
            item.DeleterId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
            item.RemoveDateTime = DateTime.Now;
        }
        if (request.lstGuildForProductGuild != null)
        {
            foreach (var item in request.lstGuildForProductGuild)
            {
                clsProductGuild productGuild = new clsProductGuild
                {
                    ProductId = request.ProductId,
                    GuildId = item
                };
                _context.ProductGuilds.Add(productGuild);
            }
        }
        _context.SaveChanges();

        return new ResultDto
        {
            IsSuccess = true,
            Message = ConstantKeys.UpdateDoneSuccessfully
        };
    }
}