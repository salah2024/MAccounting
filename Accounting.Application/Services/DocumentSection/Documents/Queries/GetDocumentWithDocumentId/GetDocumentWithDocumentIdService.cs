using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;
using Accounting.Application.Interface.DocumentSection.Documents.Queries.GetDocumentWithId;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.DocumentSection.Documents.Queries.GetDocumentWithDocumentId;

public class GetDocumentWithDocumentIdService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetDocumentWithDocumentIdService
{
    private readonly IDataBaseContext _context = context;
    //private IHttpContextAccessor _httpContextAccessor= httpContextAccessor;
    Guid LanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public ResultDto<ResultGetDocumentWithDocumentIdDto> GetDocumentWithDocumentId(RequestGetDocumentWithDocumentIdDto Request)
    {
        var qryAllDocument = _context.Documents.Include(x => x.DocumentOtherCurrencies).ThenInclude(x => x.CurrencyType).OrderByDescending(x => x.InsertDateTime)
            .Select(
                x => new ResultGetDocumentWithDocumentIdDto()
                {
                    Number = x.Number.ToString(),
                    Date = x.Date,
                    Comment = x.Comment != null ? x.Comment : "",
                    DocumentId = x.ID,
                    factorTypeName = x.factorType == FactorType.StoreHouseReciept ? "StorehouseReciept" : x.factorType == FactorType.SellFactor ? "SellFactor" : null,
                    RecordId = x.RecordId,
                    TypeName = x.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                               x.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).Single().Name : x.BaseInfo.Name,
                    FactorCode = x.FactorCode,
                    OtherCurrencyTypeName = x.DocumentOtherCurrencies.FirstOrDefault() != null ? x.DocumentOtherCurrencies.Single().CurrencyType.Name : "",
                    AllCreditorAmount = x.DocumentDetailses.Where(x => x.AccountingHead.IsActive == true).Sum(xx => xx.CreditorAmount),
                    AllDebtorAmount = x.DocumentDetailses.Where(x => x.AccountingHead.IsActive == true).Sum(xx => xx.DebtorAmount),
                }).AsQueryable();

        return new ResultDto<ResultGetDocumentWithDocumentIdDto>()
        {
            Data = new ResultGetDocumentWithDocumentIdDto(),
            IsSuccess = false,
            Message = ConstantKeys.ListErrorMessageOccurred, //"An error occurred while listing",//خطا در لیست گیری صورت گرفت
        };
    }
}