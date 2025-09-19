using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertStoreHouseRecieptDocsMedia;



public interface IInsertStoreHouseRecieptDocsMediaService
{
    ResultDto InsertStoreHouseRecieptDocsMedia(NewStoreHouseRecieptMediaFrm request);
}