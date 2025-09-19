using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValue;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;

namespace Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValue;

public class GetAllLanguageKeyValueService: IGetAllLanguageKeyValueService
{
    private readonly IDataBaseContext _context;
    public GetAllLanguageKeyValueService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultAllLanguageKeyValueDto>> GetAllLanguageKeyValue(RequestGetAllLanguageKeyValueDto Request)
    {
        try
        {
            int rowsCount = 0;
            var qryAllLanguageKeyValues =
                _context.LanguageKeyValues.Select(p => new ResultAllLanguageKeyValueDto
                {
                    LanguageKeyValueName = p.Name,
                    LanguageKeyValueDescription = p.Description,
                    LanguageKeyValueId = p.ID,
                }).AsQueryable();

            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultAllLanguageKeyValueDto> lstAllLanguageKeyValues = new List<ResultAllLanguageKeyValueDto>();
            if (qryAllLanguageKeyValues != null)
            {
                //if (strParameter.Length == 0)
                //{
                //    lstAllLanguageKeyValues = lstAllLanguageKeyValues.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                //}
                //else 
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qryAllLanguageKeyValues = qryAllLanguageKeyValues.Where(x => x.LanguageKeyValueName.Contains(strSearchValue) || x.LanguageKeyValueDescription.Contains(strSearchValue));
                    lstAllLanguageKeyValues = qryAllLanguageKeyValues.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }
                else
                {
                    foreach (var item in strParameter)
                    {
                        switch (item.ToLower())
                        {
                            case "name":
                            {
                                qryAllLanguageKeyValues = qryAllLanguageKeyValues.Where(x => x.LanguageKeyValueName.Contains(strSearchValue));
                                break;
                            }
                            case "description":
                            {
                                qryAllLanguageKeyValues = qryAllLanguageKeyValues.Where(x => x.LanguageKeyValueDescription.Contains(strSearchValue));
                                break;
                            }
                            default:
                                break;
                        }
                    }
                    lstAllLanguageKeyValues = qryAllLanguageKeyValues.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }
                return new ResultDto<List<ResultAllLanguageKeyValueDto>>()
                {
                    Data = lstAllLanguageKeyValues,
                    IsSuccess = true,
                    Message = "The list was returned correctly",
                    ListCount = rowsCount
                };
            }
            else
            {
                return new ResultDto<List<ResultAllLanguageKeyValueDto>>()
                {
                    Data = new List<ResultAllLanguageKeyValueDto>(),
                    IsSuccess = false,
                    Message = "An error occurred while listing",
                };
            }
        }
        catch (Exception)
        {
            return new ResultDto<List<ResultAllLanguageKeyValueDto>>
            {
                Data = new List<ResultAllLanguageKeyValueDto>(),
                IsSuccess = false,
                Message = "error in system",
            };
        }
    }
}