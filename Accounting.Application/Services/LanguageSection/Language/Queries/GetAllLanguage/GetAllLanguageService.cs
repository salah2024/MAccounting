using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguage;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguage;

public class GetAllLanguageService : IGetAllLanguageService
{
    private readonly IDataBaseContext _context;

    public GetAllLanguageService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllLanguageDto>> GetAllLanguage(RequestGetAllLanguageDto Request)
    {
        int rowsCount = 0;
        var qryAllLanguages =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageDto
                {
                    Description = p.Description,
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).AsQueryable();

        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<ResultGetAllLanguageDto> lstAllLanguages = new List<ResultGetAllLanguageDto>();
        if (qryAllLanguages != null)
        {
            //if (strParameter.Length == 0)
            //{
            //    lstAllLanguages = lstAllLanguages.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            //}
            //else 
            if (strParameter.Contains("All") || strParameter[0] == "")
            {
                qryAllLanguages = qryAllLanguages.Where(x => x.LanguageName.Contains(strSearchValue) || x.Description.Contains(strSearchValue));
                lstAllLanguages = qryAllLanguages.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "name":
                            {
                                qryAllLanguages = qryAllLanguages.Where(x => x.LanguageName.Contains(strSearchValue));
                                break;
                            }
                        case "description":
                            {
                                qryAllLanguages = qryAllLanguages.Where(x => x.Description.Contains(strSearchValue));
                                break;
                            }
                        default:
                            break;
                    }
                }
                lstAllLanguages = qryAllLanguages.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            return new ResultDto<List<ResultGetAllLanguageDto>>()
            {
                Data = lstAllLanguages,
                IsSuccess = true,
                Message = "The list was returned correctly",
                ListCount = rowsCount
            };
        }
        else
        {
            return new ResultDto<List<ResultGetAllLanguageDto>>()
            {
                Data = new List<ResultGetAllLanguageDto>(),
                IsSuccess = false,
                Message = "An error occurred while listing",
            };
        }

    }
}