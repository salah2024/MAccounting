using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetPercentOrCurrencyForInsertPMSHR;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetPercentOrCurrencyForInsertPMSHR;

public class GetPercentOrCurrencyForInsertPMSHRService(IDataBaseContext context) : IGetPercentOrCurrencyForInsertPMSHRService
{
    private readonly IDataBaseContext _context = context;

    public ResultDto<List<ResultGetPercentOrCurrencyForInsertPMSHRDto>> GetPercentOrCurrencyForInsertPMSHR()
    {
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "currencyorpercenttype")
           .Select(x => new ResultGetPercentOrCurrencyForInsertPMSHRDto()
           {
               Id = x.ID,
               Name = x.Name,
               Order = x.Order
           }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultGetPercentOrCurrencyForInsertPMSHRDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}