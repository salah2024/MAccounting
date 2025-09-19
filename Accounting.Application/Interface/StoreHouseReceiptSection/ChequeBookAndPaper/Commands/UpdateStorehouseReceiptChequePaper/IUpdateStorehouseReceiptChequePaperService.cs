using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.UpdateStorehouseReceiptChequePaper;



public interface IUpdateStorehouseReceiptChequePaperService
{
    ResultDto UpdateStorehouseReceiptChequePaper(UpdateStorehouseReceiptChequePaperFrm Request);
}