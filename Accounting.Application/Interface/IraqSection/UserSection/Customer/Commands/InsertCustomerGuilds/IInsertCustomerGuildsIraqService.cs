using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerGuilds;
using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerGuilds;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.InsertCustomerGuilds;

public interface IInsertCustomerGuildsIraqService
{
    public ResultDto InsertCustomerGuildIraq(RequestCustomerGuildListForInsertIraqDto Request);
}