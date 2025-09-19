using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptType;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptType;

public class GetStoreHouseReceiptTypeService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetStoreHouseReceiptTypeService
{
    private IDataBaseContext _context = context;
    private Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();

    public ResultDto<List<ResultGetStorehouseReceiptTypeDto>> GetStoreHouseReceiptType(ResultGetTokenDto resultGetTokenDto)
    {
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "storehousereceipttype").Select(x => new ResultGetStorehouseReceiptTypeDto()
        {
            Id = x.ID,
            Name = x.Name,
            ShowName = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                   x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name : x.Name,
            Order = x.Order
        }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultGetStorehouseReceiptTypeDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}