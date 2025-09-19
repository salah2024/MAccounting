using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeWithId;

public class GetBaseInfoTypeWithIdService: IGetBaseInfoTypeWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public GetBaseInfoTypeWithIdService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    public ResultDto<ResultBaseInfoTypeDto> GetBaseInfoTypeWithId(RequestBaseInfoTypeDto Request)
    {
        Guid LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();//Guid.Parse(LangId);
        var qryBaseInfoType = _context.BaseInfoTypes.Where(x => x.ID == Request.BaseInfoTypeId)
            .Select(x => new ResultBaseInfoTypeDto()
            {
                Name = x.BaseInfoTypeTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.BaseInfoTypeTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
                Description = x.BaseInfoTypeTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.BaseInfoTypeTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description : x.Description,
            }).AsQueryable();
        if (qryBaseInfoType.Count() != 0)
        {
            string strMessage = "The record found";
            ResultBaseInfoTypeDto ResultBaseInfoType = qryBaseInfoType.FirstOrDefault();
            return new ResultDto<ResultBaseInfoTypeDto>()
            {
                Data = ResultBaseInfoType,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = "The record was not found";
            return new ResultDto<ResultBaseInfoTypeDto>()
            {
                Data = new ResultBaseInfoTypeDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}