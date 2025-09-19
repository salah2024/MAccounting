using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerGuilds;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Commands.InsertCustomerGuilds;

public interface IInsertCustomerGuildsService
{
    public ResultDto InsertCustomerGuild(RequestCustomerGuildListForInsertDto Request);
}