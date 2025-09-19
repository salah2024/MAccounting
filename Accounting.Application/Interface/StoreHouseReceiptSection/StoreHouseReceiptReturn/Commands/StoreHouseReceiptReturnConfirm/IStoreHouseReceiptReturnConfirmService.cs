using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.StoreHouseReceiptReturnConfirm;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.StoreHouseReceiptReturnConfirm;

public interface IStoreHouseReceiptReturnConfirmService
{
    ResultDto StoreHouseReceiptReturnConfirm(RequestStoreHouseReceiptReturnConfirmDto reqFrm);
}
