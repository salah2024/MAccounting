using Accounting.Application.Services.ProductSection.ProductGuild.Commands.InsertProductGuild;
using Accounting.Application.Services.ProductSection.ProductGuild.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductGuild.Commands.InsertProductGuild;

public interface IInsertProductGuildService
{
    ResultDto<ResultInsertNewProductGuildDto> InsertProductGuild(NewProductGuildFrm request);
}