using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.DeleteSupplierCorrespondence;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.DeleteSupplierCorrespondenceMedia;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.InsertNewSupplierCorrespondence;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.InsertNewSupplierCorrespondenceMedias;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.UpdateSupplierCorrespondence;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondence;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondenceMedia;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllSupplierForInsertSC;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllUsersInSupplierForInsertSC;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetMediaTypeForSupplierCorrespondenceMedia;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetSupplierCorrespondenceMediaWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Supplier.SupplierCorrespondence;

public interface ISupplierCorrespondenceFacad
{
    IInsertNewSupplierCorrespondenceService insertNewSupplierCorrespondenceService { get; }
    IGetAllSupplierForInsertSCService getAllSupplierForInsertSCService { get; }
    IGetAllUsersInSupplierForInsertSCService getAllUsersInSupplierForInsertSCService { get; }
    IGetAllSupplierCorrespondenceService getAllSupplierCorrespondenceService { get; }
    IDeleteSupplierCorrespondenceService deleteSupplierCorrespondenceService { get; }
    IUpdateSupplierCorrespondenceService updateSupplierCorrespondenceService { get; }
    IInsertNewSupplierCorrespondenceMediasService insertNewSupplierCorrespondenceMediasService { get; }
    IDeleteSupplierCorrespondenceMediaService deleteSupplierCorrespondenceMediaService { get; }
    IGetAllSupplierCorrespondenceMediaService getAllSupplierCorrespondenceMediaService { get; }
    IGetSupplierCorrespondenceMediaWithIdService getSupplierCorrespondenceMediaWithIdService { get; }
    IGetMediaTypeForSupplierCorrespondenceMediaService getMediaTypeForSupplierCorrespondenceMediaService { get; }

}
