using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierInfo.Queries.GetPostInPlaceTypeForSupplierTask;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetPostInPlaceTypeForSupplierTask;
public class GetPostInPlaceTypeForSupplierTaskService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetPostInPlaceTypeForSupplierTaskService
{
    private IDataBaseContext _context = context;
    private Guid LanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public async Task<ResultDto<List<ResultGetAllPostInPlaceTypeDto>>> GetPostInPlaceTypeForSupplierInfoTask()
    {
        List<ResultGetAllPostInPlaceTypeDto> PostInPlaceType = await _context.BaseInfos.Include(x => x.BaseInfoType).Include(x => x.BaseInfoTranslates)
            .Where(x => x.BaseInfoType.Name.ToLower() == "postinplacetype")
            .Select(x => new ResultGetAllPostInPlaceTypeDto()
            {
                ID = x.ID,
                Name = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
            }).ToListAsync();

        return new ResultDto<List<ResultGetAllPostInPlaceTypeDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = PostInPlaceType,
            ListCount = PostInPlaceType.Count()
        };
    }
}