using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.Documents.Queries.GetDocumentWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.DocumentSection.Documents.Queries.GetDocumentWithId;

public class GetDocumentWithIdService(IDataBaseContext context) : IGetDocumentWithIdService
{
    private readonly IDataBaseContext _context= context;

    public ResultDto<ResultDocumentDto> GetDocumentWithId(RequestDocumentDto Request)
    {
        var qryDocument = _context.Documents.Include(x => x.DocumentOtherCurrencies).Where(x => x.ID == Request.DocumentId)
            .Select(x => new ResultDocumentDto()
            {
                Date = x.Date,
                Comment = x.Comment != null ? x.Comment : "",
                Number = x.Number,
                OtherCurrencyTypeId = x.DocumentOtherCurrencies.FirstOrDefault() != null ? x.DocumentOtherCurrencies.Single().CurrencyTypeId : null,
            }).AsQueryable();
        if (qryDocument.Count() != 0)
        {
            ResultDocumentDto? ResultDocument = qryDocument.FirstOrDefault();
            return new ResultDto<ResultDocumentDto>()
            {
                Data = ResultDocument,
                IsSuccess = true,
                Message = ConstantKeys.RecordFound, //"The record found",
            };
        }
        else
        {
            return new ResultDto<ResultDocumentDto>()
            {
                Data = null,
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound, //"The record was not found",
            };
        }
    }
}