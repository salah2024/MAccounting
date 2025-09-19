using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithLanguageId;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithLanguageId;



public class GetLanguageAndLanguageKeyValueEqualWithLanguageIdService : IGetLanguageAndLanguageKeyValueEqualWithLanguageIdService
{
    private readonly IDataBaseContext _context;
    public GetLanguageAndLanguageKeyValueEqualWithLanguageIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultLanguageAndLanguageKeyValueEqualWithLanguageIdDto>> GetLanguageAndLanguageKeyValueEqualWithLanguageId(RequestLanguageAndLanguageKeyValueWithLanguageIdDto Request)
    {
            int rowsCount = 0;
            var qry =
                _context.Language_LanguageKeyValues.Include(p => p.languageKeyValue).Include(p => p.language)
                    .Where(x=>x.LanguageId == Request.LanguageId)
                    .Select(p => new ResultLanguageAndLanguageKeyValueEqualWithLanguageIdDto
                    {
                        Language_LanguageKeyValueId=p.ID,
                        LanguageKeyValueName = p.languageKeyValue.Name.ToLower(),
                        LanguageName = p.language.Name,
                        Equal = p.Equal,
                    }).AsQueryable();


            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultLanguageAndLanguageKeyValueEqualWithLanguageIdDto> lstAllLanguageAndLanguageKeyValueEquals = new List<ResultLanguageAndLanguageKeyValueEqualWithLanguageIdDto>();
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
                return new ResultDto<List<ResultLanguageAndLanguageKeyValueEqualWithLanguageIdDto>>()
                {
                    Data = lstAllLanguageAndLanguageKeyValueEquals,
                    IsSuccess = true,
                    Message = "The list was returned correctly",
                    ListCount = rowsCount
                };
            }
            else
            {
                return new ResultDto<List<ResultLanguageAndLanguageKeyValueEqualWithLanguageIdDto>>()
                {
                    Data = new List<ResultLanguageAndLanguageKeyValueEqualWithLanguageIdDto>(),
                    IsSuccess = false,
                    Message = "An error occurred while listing",
                };
            }
       
    }
}