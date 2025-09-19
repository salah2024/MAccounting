using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductGuild.Commands.InsertProductGuild;
using Accounting.Application.Services.ProductSection.ProductGuild.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.ProductSection.ProductGuild.Commands.InsertProductGuild;

public class InsertProductGuildService: IInsertProductGuildService
{
    private readonly IDataBaseContext _context;

    public InsertProductGuildService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultInsertNewProductGuildDto> InsertProductGuild(NewProductGuildFrm request)
    {
        List<clsProductGuild> ProductGuild = _context.ProductGuilds.Where(x => x.ProductId == request.ProductId).ToList();
        foreach (var item in ProductGuild)
        {
            item.IsDeleted = true;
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
            _context.SaveChanges();
        }

        return new ResultDto<ResultInsertNewProductGuildDto>
        {
            IsSuccess = true,
            Message = ConstantKeys.InsertDoneSuccessfully,
            Data = new ResultInsertNewProductGuildDto()
        };
    }
}