using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Commands.InsertAutoDoc;
using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDoc;
using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDocByFilterService;
using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllAutoDocumentingType;
using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllSellFactorForAutoDoc;
using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllUsersWithUserGroupForAutoDoc;
using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetLastDocumentNumber;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Document;

public interface IAutoDocumentingTypeFacad
{
    IGetAllAutoDocumentingTypeService getAllAutoDocumentingTypeService { get; }
    IGetAllAccountingHeadForAutoDocByFilterService getAllAccountingHeadForAutoDocByFilterService { get; }
    IGetAllAccountingHeadForAutoDocService getAllAccountingHeadForAutoDocService { get; }
    IInsertAutoDocService insertAutoDocService { get; }
    IGetAllSellFactorForAutoDocService getAllSellFactorForAutoDocService { get; }
    IGetLastDocumentNumberService getLastDocumentNumberService { get; }
    IGetAllUsersWithUserGroupForAutoDocService getAllUsersWithUserGroupForAutoDocService { get; }
}
