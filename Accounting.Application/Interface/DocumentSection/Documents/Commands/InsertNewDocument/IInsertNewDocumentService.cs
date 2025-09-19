using Accounting.Application.Services.DocumentSection.Documents.Commands.InsertNewDocument;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.Documents.Commands.InsertNewDocument;

public interface IInsertNewDocumentService
{
    public Task<ResultDto<ResultAddNewDocumentDto>> InsertNewDocument();
}