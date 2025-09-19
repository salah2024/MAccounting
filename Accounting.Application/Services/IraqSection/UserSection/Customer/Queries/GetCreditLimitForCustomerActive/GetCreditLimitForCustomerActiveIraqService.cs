using Accounting.Application.Interface.IraqSection.UserSection.CreditLimitForCustomer.Queries.GetCreditLimitForCustomerActive;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCreditLimitForCustomerActive;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCreditLimitForCustomerActiveIraq;

public class GetCreditLimitForCustomerActiveIraqService : IGetCreditLimitForCustomerActiveIraqService
{
    private readonly IDataBaseContext _context;

    public GetCreditLimitForCustomerActiveIraqService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultCreditLimitForCustomerActiveIraqDto>> GetCreditLimitForCustomerActiveIraq(RequestCreditLimitForCustomerActiveIraqDto Request)
    {
        List<ResultCreditLimitForCustomerActiveIraqDto> lstResult =
            _context.CreditLimitForCustomers.Where(x => x.UserInfoId == Request.UserInfoId && x.IsActive == true)
                .Select(x => new ResultCreditLimitForCustomerActiveIraqDto()
                {
                    Amount = x.Amount,
                    //Date = x.Date,
                    IsCash = x.IsCash,
                }).ToList();
        return new ResultDto<List<ResultCreditLimitForCustomerActiveIraqDto>>
        {
            IsSuccess = true,
            Message = "The record was returned correctly",
            Data = lstResult
        };
    }
}