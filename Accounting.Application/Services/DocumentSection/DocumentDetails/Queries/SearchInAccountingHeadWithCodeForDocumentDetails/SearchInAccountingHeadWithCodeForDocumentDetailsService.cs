using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.SearchInAccountingHeadWithCodeForDocumentDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.SearchInAccountingHeadWithCodeForDocumentDetails;



public class SearchInAccountingHeadWithCodeForDocumentDetailsService : ISearchInAccountingHeadWithCodeForDocumentDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public SearchInAccountingHeadWithCodeForDocumentDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultSearchInAccountingHeadWithCodeForDocumentDetailsDto>
        SearchInAccountingHeadWithCodeForDocumentDetails(RequestSearchInAccountingHeadWithCodeForDocumentDetailsDto Request)
    {
        ResultSearchInAccountingHeadWithCodeForDocumentDetailsDto AccountingHead = _context.AccountingHeads.Where(x => x.Code == Request.Code)
            .Select(p => new ResultSearchInAccountingHeadWithCodeForDocumentDetailsDto
            {
                AccountingHeadId = p.ID,
                ParentId = p.ParentId
            }).FirstOrDefault();

        if (AccountingHead != null)
        {
            bool IsHasChild = _context.AccountingHeads.Any(x => x.ParentId == AccountingHead.AccountingHeadId);
            if (IsHasChild || AccountingHead.ParentId == null)//بخش دوم بررسی بخاطر اینکه سرفصل انتخابی جزو حساب های اصلی نباشد
            {
                string strMessage = "The found account head cannot be used for document details";//سرفصل حساب یافته شده قابل استفاده برای ریز اسناد نمیباشد
                return new ResultDto<ResultSearchInAccountingHeadWithCodeForDocumentDetailsDto>()
                {
                    Data = null,
                    IsSuccess = false,
                    Message = strMessage,
                    ListCount = 0
                };
            }
            else
            {
                string strMessage = "Accounting head found";
                return new ResultDto<ResultSearchInAccountingHeadWithCodeForDocumentDetailsDto>()
                {
                    Data = AccountingHead,
                    IsSuccess = true,
                    Message = strMessage,
                    ListCount = 0
                };
            }
        }
        else
        {
            string strMessage = "Accounting head was not found";
            return new ResultDto<ResultSearchInAccountingHeadWithCodeForDocumentDetailsDto>()
            {
                Data = null,
                IsSuccess = false,
                Message = strMessage,
                ListCount = 0
            };
        }
    }
}