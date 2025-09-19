using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfo;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfo;

public class GetAllBaseInfoService : IGetAllBaseInfoService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public GetAllBaseInfoService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    public ResultDto<List<ResultGetAllBaseInfoDto>> GetAllBaseInfo(RequestGetAllBaseInfoDto Request)
    {

        int rowsCount = 0;
        var LanguageId = _httpContextAccessor.HttpContext.GetLoggedInUserId(); //Guid.Parse(resultGetTokenDto.LanguageId);
        var qryAllBaseInfo = _context.BaseInfos.Where(x => x.BaseInfoTypeId == Request.BaseInfoTypeId)
            .Select(p => new ResultGetAllBaseInfoDto()
            {
                Name = p.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == LanguageId) != null ?
                    p.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == LanguageId).Name : p.Name,
                Description = p.BaseInfoTranslates.FirstOrDefault(x=> x.LanguageId == LanguageId) != null ?
                    p.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == LanguageId).Description : p.Description,
                BaseInfoId = p.ID,
                BaseInfoTypeName = p.BaseInfoType.BaseInfoTypeTranslates.FirstOrDefault(x => x.LanguageId == LanguageId) != null ?
                    p.BaseInfoType.BaseInfoTypeTranslates.FirstOrDefault(x => x.LanguageId == LanguageId).Name : p.Name,
                Order = p.Order
            }).OrderBy(x => x.Order).AsQueryable();
        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<ResultGetAllBaseInfoDto> lstAllBaseInfoes = new List<ResultGetAllBaseInfoDto>();
        if (qryAllBaseInfo != null)
        {
            //if (strParameter.Length == 0)
            //{
            //    lstAllBaseInfoes = lstAllBaseInfoes.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            //}
            //else 
            if (strParameter.Contains("All") || strParameter.Length - 1 == 0)
            {
                qryAllBaseInfo = qryAllBaseInfo.Where(x => x.Name.Contains(strSearchValue) || x.Description.Contains(strSearchValue));
                lstAllBaseInfoes = qryAllBaseInfo.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "name":
                        {
                            qryAllBaseInfo = qryAllBaseInfo.Where(x => x.Name.Contains(strSearchValue));
                            break;
                        }
                        case "description":
                        {
                            qryAllBaseInfo = qryAllBaseInfo.Where(x => x.Description.Contains(strSearchValue));
                            break;
                        }
                        default:
                            break;
                    }
                }
                lstAllBaseInfoes = qryAllBaseInfo.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllBaseInfoDto>>()
            {
                Data = lstAllBaseInfoes,
                IsSuccess = true,
                Message = strMessage,
                ListCount = rowsCount
            };
        }
        else
        {
            string strMessage = "An error occurred while listing";
            return new ResultDto<List<ResultGetAllBaseInfoDto>>()
            {
                Data = new List<ResultGetAllBaseInfoDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}