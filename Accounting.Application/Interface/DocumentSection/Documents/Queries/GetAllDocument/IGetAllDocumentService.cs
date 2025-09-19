using Accounting.Application.Services.DocumentSection.Documents.Queries.GetAllDocument;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.Documents.Queries.GetAllDocument;

public interface IGetAllDocumentService
{
    ResultDto<List<ResultGetAllDocumentDto>> GetAllDocument(RequestGetAllDocumentDto request);
}