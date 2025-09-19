using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Accounting.Domain.Entities.Identity;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.ActiveDeActiveCustomer;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.ActiveDeActiveUser;

public class ActiveDeActiveCustomerIraqService : IActiveDeActiveCustomerIraqService
{
    private readonly IDataBaseContext _context;
    public ActiveDeActiveCustomerIraqService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto ActiveDeActiveCustomerIraq(ActiveDeActiveCustomerIraqFrm request)
    {
        clsUserInfo CustomerInfo = _context.Users.Where(x => x.Id == request.CustomerId).FirstOrDefault();
        if (CustomerInfo != null)
        {
            CustomerInfo.IsActive = !CustomerInfo.IsActive;
            _context.SaveChanges();
            return new ResultDto
            {
                IsSuccess = true,
                Message = "update was done correctly",
            };
        }
        else
        {
            return new ResultDto
            {
                IsSuccess = true,
                Message = "can not find Customer",
            };
        }
    }
}