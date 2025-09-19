using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceIntoClass;

namespace Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoClass;

public class GetAllCustomerPlaceInfoClassService(IDataBaseContext context) : IGetAllCustomerPlaceInfoClassService
{
    public async Task<ResultDto<List<ResultGetAllCustomerPlaceInfoClassDto>>> GetAllCustomerPlaceInfoClass()
    {
        var result = new ResultDto<List<ResultGetAllCustomerPlaceInfoClassDto>>();
        try
        {
            var GetAllCustomerPlaceInfoClass = await context.BaseInfos
                .Where(b => b.BaseInfoType.Name.ToLower() == "customerplaceclass")
                .OrderBy(x => x.Order)
                .Select(bi => new ResultGetAllCustomerPlaceInfoClassDto()
                {
                    CustomerPlaceInfoClassId = bi.ID,
                    CustomerPlaceInfoClassName = bi.Name
                }).ToListAsync();
            if (GetAllCustomerPlaceInfoClass.Any())
            {
                result.IsSuccess = true;
                result.Message = "The list was returned correctly";
                result.Data = GetAllCustomerPlaceInfoClass;
                result.ListCount = GetAllCustomerPlaceInfoClass.Count;
            }
            else
            {
                result.Message = "No record found";
                result.Data = new List<ResultGetAllCustomerPlaceInfoClassDto>();
            }
        }
        catch (Exception e)
        {
            result.Message = "An error occurred while listing";
            result.Data = new List<ResultGetAllCustomerPlaceInfoClassDto>();
        }

        return result;

    }
}