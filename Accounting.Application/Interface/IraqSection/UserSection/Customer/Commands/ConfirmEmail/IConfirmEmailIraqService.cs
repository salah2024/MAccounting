using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.ConfirmEmail;

public interface IConfirmEmailIraqService
{
    Task<ResultDto> ConfirmEmailIraq(string email, Guid activationToken);
}
