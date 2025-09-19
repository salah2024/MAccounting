using Accounting.Application.Services.DocumentSection.Documents.Commands.DeleteDocument;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.Documents.Commands.DeleteDocument;

public interface IDeleteDocumentService
{
    public Task<ResultDto> DeleteDocument(RequestDeleteDocumentDto request);
}