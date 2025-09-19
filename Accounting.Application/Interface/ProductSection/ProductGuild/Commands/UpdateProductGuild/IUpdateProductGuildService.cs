using Accounting.Application.Services.ProductSection.ProductGuild.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductGuild.Commands.UpdateProductGuild;

public interface IUpdateProductGuildService
{
    ResultDto UpdateProductGuild(UpdateProductGuildFrm request);
}