using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.DeleteSupplierCircular;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.DeleteSupplierCircularMedia;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.InsertNewSupplierCircularMedias;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.InsertSupplierCircular;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.UpdateSupplierCircular;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetAllSupplierCircularMedia;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetAllSupplierForSC;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetMediaTypeForSupplierCircularMedia;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetSupplierCircularMediaWithId;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetSupplierCircularWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Supplier.SupplierCircular;

public interface ISupplierCircularFacad
{
    IInsertSupplierCircularService insertSupplierCircularService { get; }
    IGetAllSupplierForSCService getAllSupplierForSCService { get; }
    IUpdateSupplierCircularService updateSupplierCircularService { get; }
    IGetSupplierCircularWithIdService getSupplierCircularWithIdService { get; }
    IDeleteSupplierCircularService deleteSupplierCircularService { get; }
    IInsertNewSupplierCircularMediasService insertNewSupplierCircularMediasService { get; }
    IDeleteSupplierCircularMediaService deleteSupplierCircularMediaService { get; }
    IGetAllSupplierCircularMediaService getAllSupplierCircularMediaService { get; }
    IGetSupplierCircularMediaWithIdService getSupplierCircularMediaWithIdService { get; }
    IGetMediaTypeForSupplierCircularMediaService getMediaTypeForSupplierCircularMediaService { get; }
}
