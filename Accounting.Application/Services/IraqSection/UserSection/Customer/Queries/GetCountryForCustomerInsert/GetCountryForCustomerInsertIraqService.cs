using Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetCountryForCustomerInsert;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCountryForCustomerInsert;
using Accounting.Common.Constants;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCountryForCustomerInsertIraq;

public class GetCountryForCustomerInsertIraqService : IGetCountryForCustomerInsertIraqService
{
    private readonly IDataBaseContext _context;
    public GetCountryForCustomerInsertIraqService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultAllCountryForCustomerInsertIraqDto>> GetCountryForCustomerInsertIraq()
    {
        var AllCountry = _context.ProvinceCities
            .Where(x => x.ParentId == null)
            .Select(p => new ResultAllCountryForCustomerInsertIraqDto()
            {
                CountryId = p.ID,
                Name = p.Name,
                Priority = p.Priority,
            }).OrderBy(x => x.Priority).ToList();

        return new ResultDto<List<ResultAllCountryForCustomerInsertIraqDto>>()
        {
            Data = AllCountry,
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly //"The list was returned correctly",
        };
    }
}