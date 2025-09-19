using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Commands.InsertCustomerMedia;

public interface IInsertCustomerMediaService
{
    ResultDto InsertCustomerMedia(NewCustomerMediaFrm request);
}