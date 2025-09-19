using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetDocumentDetailsCurrencyType;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.DocumentDetailsSection.DocumentDetails.Queries.GetDocumentDetailsCurrencyType;



public interface IGetDocumentDetailsCurrencyTypeService
{
    Task<ResultDto<List<ResultGetDocumentDetailsCurrencyTypeDto>>> GetDocumentDetailsCurrencyType();
}