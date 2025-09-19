using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDocByFilterService;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.AccountingHead;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDocByFilter;

public class GetAllAccountingHeadForAutoDocByFilterService : IGetAllAccountingHeadForAutoDocByFilterService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly List<clsAccountingHead> _accountingHead;
    public GetAllAccountingHeadForAutoDocByFilterService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _accountingHead = _context.AccountingHeads.ToList();
    }

    private List<ResultGetAllAutoDocumentingTypeDto> GetAllParent(List<ResultGetAllAutoDocumentingTypeDto> lstAH, Guid? ParentId)
    {
        ResultGetAllAutoDocumentingTypeDto accountingHead = _accountingHead.Select(x => new ResultGetAllAutoDocumentingTypeDto
        {
            Id = x.ID,
            Name = x.Name,
            Code = x.Code,
            ParentId = x.ParentId,
            IsNode = false
        }).SingleOrDefault(x => x.Id == ParentId);
        if (accountingHead != null)
        {
            lstAH.Add(accountingHead);
            GetAllParent(lstAH, accountingHead.ParentId);
        }
        return lstAH;
    }

    private List<ResultGetAllAutoDocumentingTypeDto> GetAllChild(List<ResultGetAllAutoDocumentingTypeDto> lstAH, Guid? Id)
    {
        List<ResultGetAllAutoDocumentingTypeDto> lstAccountingHead = _accountingHead
            .Select(x => new ResultGetAllAutoDocumentingTypeDto
            {
                Id = x.ID,
                Name = x.Name,
                Code = x.Code,
                ParentId = x.ParentId
            }).Where(x => x.ParentId == Id).ToList();
        if (lstAccountingHead.Count != 0)
        {
            foreach (var item in lstAccountingHead)
            {
                bool bln = _accountingHead.Any(x => x.ParentId == item.Id);
                if (bln)
                {
                    item.IsNode = false;
                    lstAH.Add(item);
                    GetAllChild(lstAH, item.Id);
                }
                else
                {
                    item.IsNode = true;
                    lstAH.Add(item);
                }
            }
        }
        return lstAH;
    }

    public ResultDto<List<ResultGetAllAutoDocumentingTypeDto>> GetAllAccountingHeadForAutoDocByFilter(RequestGetAllAutoDocumentingTypeDto Request)
    {
        var LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        Guid AccountingHeadId = _context.AccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToLower() == Request.TypeName.ToLower()).AccountingHeadId;
        ResultGetAllAutoDocumentingTypeDto currentAH = _accountingHead.Select(x => new ResultGetAllAutoDocumentingTypeDto
        {
            Id = x.ID,
            Code = x.Code,
            Name = x.Name,
            ParentId = x.ParentId
        }).Single(x => x.Id == AccountingHeadId);

        bool bln = _accountingHead.Any(x => x.ParentId == currentAH.Id);
        if (bln)
            currentAH.IsNode = false;
        else
            currentAH.IsNode = true;

        List<ResultGetAllAutoDocumentingTypeDto> lstAH = new List<ResultGetAllAutoDocumentingTypeDto>();
        lstAH.Add(currentAH);
        lstAH = GetAllParent(lstAH, currentAH.ParentId);
        if (bln)
            lstAH = GetAllChild(lstAH, currentAH.Id);

        return new ResultDto<List<ResultGetAllAutoDocumentingTypeDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = lstAH,
            ListCount = lstAH.Count()
        };
    }
}
