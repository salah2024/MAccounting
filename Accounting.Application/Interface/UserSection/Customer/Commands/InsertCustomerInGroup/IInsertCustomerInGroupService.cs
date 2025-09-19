using Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerInGroup;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Commands.InsertCustomerInGroup;

public interface IInsertCustomerInGroupService
{
    ResultDto InsertCustomerInGroup(RequestInsertCustomerInGroupDto Request);
}