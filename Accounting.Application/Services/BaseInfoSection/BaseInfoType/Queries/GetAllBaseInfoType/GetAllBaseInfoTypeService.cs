using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoType;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoType;

public class GetAllBaseInfoTypeService: IGetAllBaseInfoTypeService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllBaseInfoTypeService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllBaseInfoTypeDto>> GetAllBaseInfoType(RequestGetAllBaseInfoTypeDto Request,string LangId)
    {
        int rowsCount = 0;
        Guid LanguageId = Guid.Parse(LangId);
        var qryAllBaseInfoType = _context.BaseInfoTypes.Select(p => new ResultGetAllBaseInfoTypeDto()
        {
            Name = p.BaseInfoTypeTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                p.BaseInfoTypeTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : p.Name,
            Description = p.BaseInfoTypeTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                p.BaseInfoTypeTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description : p.Description,
            BaseInfoTypeId = p.ID
        }).AsQueryable();
        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<ResultGetAllBaseInfoTypeDto> lstAllBaseInfoTypees = new List<ResultGetAllBaseInfoTypeDto>();
        if (qryAllBaseInfoType != null)
        {
            //if (strParameter.Length == 0)
            //{
            //    lstAllBaseInfoTypees = lstAllBaseInfoTypees.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            //}
            //else 
            if (strParameter.Contains("All") || strParameter[0] == "")
            {
                qryAllBaseInfoType = qryAllBaseInfoType.Where(x => x.Name.Contains(strSearchValue) || x.Description.Contains(strSearchValue));
                lstAllBaseInfoTypees = qryAllBaseInfoType.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "name":
                        {
                            qryAllBaseInfoType = qryAllBaseInfoType.Where(x => x.Name.Contains(strSearchValue));
                            break;
                        }
                        case "description":
                        {
                            qryAllBaseInfoType = qryAllBaseInfoType.Where(x => x.Description.Contains(strSearchValue));
                            break;
                        }
                        default:
                            break;
                    }
                }
                lstAllBaseInfoTypees = qryAllBaseInfoType.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllBaseInfoTypeDto>>()
            {
                Data = lstAllBaseInfoTypees,
                IsSuccess = true,
                Message = strMessage,
                ListCount = rowsCount
            };
        }
        else
        {
            string strMessage = "An error occurred while listing";
            return new ResultDto<List<ResultGetAllBaseInfoTypeDto>>()
            {
                Data = new List<ResultGetAllBaseInfoTypeDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}