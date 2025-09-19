using Accounting.Application.Services.DocumentSection.Document.Queries.GetDocumentCurrencyType;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.DocumentSection.Document.Queries.GetDocumentCurrencyType;



public interface IGetDocumentCurrencyTypeService
{
    ResultDto<List<ResultGetDocumentCurrencyTypeDto>> GetDocumentCurrencyType(ResultGetTokenDto resultGetTokenDto);
}