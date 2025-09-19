using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllAutoDocumentingType;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllAutoDocumentingType;

public class GetAllAutoDocumentingTypeService: IGetAllAutoDocumentingTypeService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public GetAllAutoDocumentingTypeService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public ResultDto<List<ResultGetAutoDocumentingTypeDto>> GetAllAutoDocumentingType()
    {
        var LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        var BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).Where(x => x.BaseInfoType.Name.ToLower() == "autodocumentingtype")
            .Select(x => new ResultGetAutoDocumentingTypeDto()
        {
            Id = x.ID,
            BaseName = x.Name,
            Name = x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ? x.Name :
                       x.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name,
            Order = x.Order
        }).OrderBy(x => x.Order).ToList();

        return new ResultDto<List<ResultGetAutoDocumentingTypeDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = BaseInfo,
            ListCount = BaseInfo.Count()
        };
    }
}
