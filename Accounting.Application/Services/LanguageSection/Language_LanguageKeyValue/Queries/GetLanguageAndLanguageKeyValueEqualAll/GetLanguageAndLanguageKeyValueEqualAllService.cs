using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualAll;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualAll;



public class GetLanguageAndLanguageKeyValueEqualAllService : IGetLanguageAndLanguageKeyValueEqualAllService
{
    private readonly IDataBaseContext _context;
    public GetLanguageAndLanguageKeyValueEqualAllService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllLanguageAndLanguageKeyValueEqualDto>> GetLanguageAndLanguageKeyValueEqualAll(RequestGetAllLanguageAndLanguageKeyValueEqualDto Request)
    {
        try
        {
            int rowsCount = 0;
            var qry =
                _context.Language_LanguageKeyValues.Include(p => p.languageKeyValue).Include(p => p.language)
                    .Select(p => new ResultGetAllLanguageAndLanguageKeyValueEqualDto
                    {
                        Language_LanguageKeyValueId=p.ID,
                        LanguageKeyValueName = p.languageKeyValue.Name,
                        LanguageName = p.language.Name,
                        Equal = p.Equal,
                    }).AsQueryable();


            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultGetAllLanguageAndLanguageKeyValueEqualDto> lstAllLanguageAndLanguageKeyValueEquals = new List<ResultGetAllLanguageAndLanguageKeyValueEqualDto>();
            if (qry != null)
            {
                //if (strParameter.Length == 0)
                //{
                //    lstAllLanguageAndLanguageKeyValueEquals = lstAllLanguageAndLanguageKeyValueEquals.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                //}
                //else 
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qry = qry.Where(x => x.LanguageName.Contains(strSearchValue)
                                         || x.LanguageKeyValueName.Contains(strSearchValue) || x.Equal.Contains(strSearchValue));
                    lstAllLanguageAndLanguageKeyValueEquals = qry.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }
                else
                {
                    foreach (var item in strParameter)
                    {
                        switch (item.ToLower())
                        {
                            case "languagename":
                            {
                                qry = qry.Where(x => x.LanguageName.Contains(strSearchValue));
                                break;
                            }
                            case "languagekeyvaluename":
                            {
                                qry = qry.Where(x => x.LanguageKeyValueName.Contains(strSearchValue));
                                break;
                            }
                            case "equal":
                            {
                                qry = qry.Where(x => x.Equal.Contains(strSearchValue));
                                break;
                            }
                            default:
                                break;
                        }
                    }
                    lstAllLanguageAndLanguageKeyValueEquals = qry.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }
                return new ResultDto<List<ResultGetAllLanguageAndLanguageKeyValueEqualDto>>()
                {
                    Data = lstAllLanguageAndLanguageKeyValueEquals,
                    IsSuccess = true,
                    Message = "The list was returned correctly",
                    ListCount = rowsCount
                };
            }
            else
            {
                return new ResultDto<List<ResultGetAllLanguageAndLanguageKeyValueEqualDto>>()
                {
                    Data = new List<ResultGetAllLanguageAndLanguageKeyValueEqualDto>(),
                    IsSuccess = false,
                    Message = "An error occurred while listing",
                };
            }
        }
        catch (Exception)
        {
            return new ResultDto<List<ResultGetAllLanguageAndLanguageKeyValueEqualDto>>
            {
                IsSuccess = false,
                Message = "error in system",
                Data = new List<ResultGetAllLanguageAndLanguageKeyValueEqualDto>(),
            };
        }
    }
}