using Accounting.Application.Services.UserSection.Customer.Commands.DeleteCustomerMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Commands.DeleteCustomerMedia;

public interface IDeleteCustomerMediaService
{
    ResultDto DeleteCustomerMedia(RequestDeleteCustomerMediaDto request);
}