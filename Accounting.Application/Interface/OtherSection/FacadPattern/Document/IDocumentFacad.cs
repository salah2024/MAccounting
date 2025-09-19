using Accounting.Application.Interface.DocumentSection.Document.Queries.GetDocumentCurrencyType;
using Accounting.Application.Interface.DocumentSection.Documents.Commands.DeleteDocument;
using Accounting.Application.Interface.DocumentSection.Documents.Commands.InsertNewDocument;
using Accounting.Application.Interface.DocumentSection.Documents.Commands.UpdateDocument;
using Accounting.Application.Interface.DocumentSection.Documents.Queries.GetAllDocument;
using Accounting.Application.Interface.DocumentSection.Documents.Queries.GetDocumentWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Document;

public interface IDocumentFacad
{
    IInsertNewDocumentService insertNewDocumentService { get; }
    IUpdateDocumentService updateDocumentService { get; }
    IDeleteDocumentService deleteDocumentService { get; }
    IGetDocumentWithIdService getDocumentWithIdService { get; }
    IGetAllDocumentService getAllDocumentService { get; }
    IGetDocumentWithDocumentIdService getDocumentWithDocumentIdService { get; }
    IGetDocumentCurrencyTypeService getDocumentCurrencyTypeService { get; }
}