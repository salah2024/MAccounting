using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAccountingHeadRequiredDetailedFields;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguage;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadRequiredDetailedFields;

public class GetAccountingHeadRequiredDetailedFieldsFromBIService(IDataBaseContext context,IHttpContextAccessor httpContextAccessor) : IGetAccountingHeadRequiredDetailedFieldsFromBIService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
    public ResultDto<List<ResultGetAllRequiredDetailedFieldsDto>> GetAccountingHeadRequiredDetailedFieldsFromBI()
    {
        List<ResultGetAllRequiredDetailedFieldsDto> Result =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "AccountingHeadRequiredDetailed".ToLower()).Select(p => new ResultGetAllRequiredDetailedFieldsDto
                {
                    Description = p.Description,
                    Name = p.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == LanguageId) != null ?
                    p.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == LanguageId).Name : p.Name,
                    Id = p.ID,
                }).ToList();
        return new ResultDto<List<ResultGetAllRequiredDetailedFieldsDto>>()
        {
            Data = Result,
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            ListCount = Result.Count
        };
    }
}
