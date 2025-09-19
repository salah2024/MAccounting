using Accounting.Application.Services.DocumentSection.Documents.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.Documents.Commands.UpdateDocument;

public interface IUpdateDocumentService
{
    public ResultDto UpdateDocument(UpdateDocumentFrm reqFrm);
}