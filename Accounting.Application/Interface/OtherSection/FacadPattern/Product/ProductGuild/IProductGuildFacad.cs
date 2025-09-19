using Accounting.Application.Interface.ProductSection.ProductGuild.Commands.InsertProductGuild;
using Accounting.Application.Interface.ProductSection.ProductGuild.Commands.UpdateProductGuild;
using Accounting.Application.Interface.ProductSection.ProductGuild.Queries.GetAllGuildsForInsertProductGuild;
using Accounting.Application.Interface.ProductSection.ProductGuild.Queries.GetAllProductGuildForProduct;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductGuild;

public interface IProductGuildFacad
{
    IGetAllGuildsForInsertProductGuildService getAllGuildsForInsertProductGuildService { get; }
    IInsertProductGuildService insertProductGuildService { get; }
    IUpdateProductGuildService updateProductGuildService { get; }
    IGetAllProductGuildForProductService getAllProductGuildForProductService { get; }
}