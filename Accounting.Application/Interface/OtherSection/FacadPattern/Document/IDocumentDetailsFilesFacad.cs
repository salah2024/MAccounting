using Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Commands.DeleteDocumentDetailsFiles;
using Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Commands.InsertNewDocumentDetailsFiles;
using Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Queries.GetAllDocumentDetailsFiles;
using Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Queries.GetDocumentDetailsFilesWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Document;

public interface IDocumentDetailsFilesFacad
{
    IInsertNewDocumentDetailsFilesService insertNewDocumentDetailsFilesService { get; }
    IGetAllDocumentDetailsFilesService getAllDocumentDetailsFilesService { get; }
    IGetDocumentDetailsFilesWithIdService getDocumentDetailsFilesWithIdService { get; }
    IDeleteDocumentDetailsFilesService deleteDocumentDetailsFilesService { get; }
    //IUpdateDocumentDetailsFilesService updateDocumentDetailsFilesService { get; }
}