using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerPlaceInfoClass;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceIntoClass;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomerPlaceInfoClassIraq;

public class GetAllCustomerPlaceInfoClassIraqService : IGetAllCustomerPlaceInfoClassIraqService
{
    private IDataBaseContext _context;

    public GetAllCustomerPlaceInfoClassIraqService(IDataBaseContext context)
    {
        _context = context;
    }
    public async Task<ResultDto<List<ResultGetAllCustomerPlaceInfoClassIraqDto>>> GetAllCustomerPlaceInfoClassIraq()
    {
        var result = new ResultDto<List<ResultGetAllCustomerPlaceInfoClassIraqDto>>();
        try
        {
            var GetAllCustomerPlaceInfoClassIraq = await _context.BaseInfos
                .Where(b => b.BaseInfoType.Name.ToLower() == "customerplaceclass")
                .OrderBy(x => x.Order)
                .Select(bi => new ResultGetAllCustomerPlaceInfoClassIraqDto()
                {
                    CustomerPlaceInfoClassId = bi.ID,
                    CustomerPlaceInfoClassName = bi.Name
                }).ToListAsync();
            if (GetAllCustomerPlaceInfoClassIraq.Any())
            {
                result.IsSuccess = true;
                result.Message = "The list was returned correctly";
                result.Data =  GetAllCustomerPlaceInfoClassIraq;
                result.ListCount = GetAllCustomerPlaceInfoClassIraq.Count;
            }
            else
            {
                result.Message = "No record found";
                result.Data = new List<ResultGetAllCustomerPlaceInfoClassIraqDto>();
            }
        }
        catch (Exception e)
        {
            result.Message = "An error occurred while listing";
            result.Data = new List<ResultGetAllCustomerPlaceInfoClassIraqDto>();
        }

        return result;

    }
}