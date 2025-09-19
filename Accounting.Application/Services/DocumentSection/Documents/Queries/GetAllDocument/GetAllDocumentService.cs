using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.Documents.Queries.GetAllDocument;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.DocumentSection.Documents.Queries.GetAllDocument;

public class GetAllDocumentService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllDocumentService
{
    private readonly IDataBaseContext _context = context;
    private IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();

    public ResultDto<List<ResultGetAllDocumentDto>> GetAllDocument(RequestGetAllDocumentDto Request)
    {
        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
        CurrentCurrencyForGetAllDocumentDto BaseInfo =
                  _context.BaseInfos.Include(x => x.BaseInfoTranslates).Select(x => new CurrentCurrencyForGetAllDocumentDto
                  {
                      ID = x.ID,
                      CurrencyName = x.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == LanguageId) != null ?
                      x.BaseInfoTranslates.First(x => x.LanguageId == LanguageId).Name : x.Name,
                  }).First(x => x.ID == CurrentCurrencyId);
        string CurrentCurrencyName = BaseInfo.CurrencyName;

        int rowsCount = 0;
        var qryAllDocument = _context.Documents.Include(x => x.DocumentOtherCurrencies).ThenInclude(x => x.CurrencyType).OrderByDescending(x => x.InsertDateTime)
            .Select(
                x => new ResultGetAllDocumentDto()
                {
                    Number = x.Number.ToString(),
                    Date = x.Date,
                    Comment = x.Comment != null ? x.Comment : "",
                    DocumentId = x.ID,
                    factorTypeName = x.factorType == FactorType.StoreHouseReciept ? "StorehouseReciept" : x.factorType == FactorType.SellFactor ? "SellFactor" : null,
                    RecordId = x.RecordId,
                    TypeName = x.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                               x.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name : x.BaseInfo.Name,
                    FactorCode = x.FactorCode,
                    OtherCurrencyTypeName = x.DocumentOtherCurrencies.FirstOrDefault() != null ?
                    x.DocumentOtherCurrencies.First().CurrencyType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.DocumentOtherCurrencies.First().CurrencyType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                    x.DocumentOtherCurrencies.First().CurrencyType.Name
                    : CurrentCurrencyName,
                    AllCreditorAmount = x.DocumentDetailses.Where(x => x.AccountingHead.IsActive == true).Sum(xx => xx.CreditorAmount),
                    AllDebtorAmount = x.DocumentDetailses.Where(x => x.AccountingHead.IsActive == true).Sum(xx => xx.DebtorAmount),
                }).AsQueryable();
        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<ResultGetAllDocumentDto> lstAllDocuments = new List<ResultGetAllDocumentDto>();
        if (qryAllDocument != null)
        {
            if (strParameter.Length == 0)
            {
                lstAllDocuments = qryAllDocument.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else if (strParameter.Contains("All"))
            {
                qryAllDocument = qryAllDocument.Where(x => x.Number.Contains(strSearchValue) || x.Comment.Contains(strSearchValue));
                lstAllDocuments = qryAllDocument.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "number":
                            {
                                qryAllDocument = qryAllDocument.Where(x => x.Number.Contains(strSearchValue));
                                break;
                            }
                        case "comment":
                            {
                                qryAllDocument = qryAllDocument.Where(x => x.Comment.Contains(strSearchValue));
                                break;
                            }
                        default:
                            break;
                    }
                }
                lstAllDocuments = qryAllDocument.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            return new ResultDto<List<ResultGetAllDocumentDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",//لیست بدرستی برگشت داده شد
                Data = lstAllDocuments,
                ListCount = rowsCount

            };
        }
        else
        {
            return new ResultDto<List<ResultGetAllDocumentDto>>()
            {
                Data = new List<ResultGetAllDocumentDto>(),
                IsSuccess = false,
                Message = "An error occurred while listing",//خطا در لیست گیری صورت گرفت
            };
        }
    }
}


public class CurrentCurrencyForGetAllDocumentDto
{
    public Guid ID { get; set; }
    public string CurrencyName { get; set; }
}