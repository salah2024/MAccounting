using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllAccountingHeadForStoreHouseReceipt;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactor;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.AccountingHead;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using Stimulsoft.Blockly.Model;
using System.Reflection;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllAccountingHeadForStoreHouseReceipt;



public class GetAllAccountingHeadForStoreHouseReceiptService(IDataBaseContext context) : IGetAllAccountingHeadForStoreHouseReceiptService
{
    private readonly IDataBaseContext _context = context;
    private readonly List<clsAccountingHead> _accountingHead = context.AccountingHeads.ToList();
    public ResultDto<List<ResultGetAllAccountingHeadForStoreHouseReceiptDto>> GetAllAccountingHeadForStoreHouseReceipt()
    {
        int rowsCount = 0;
        List<ResultGetAllAccountingHeadForStoreHouseReceiptDto> lstAccountingHead = new List<ResultGetAllAccountingHeadForStoreHouseReceiptDto>();
        lstAccountingHead = _accountingHead
             .Select(p => new ResultGetAllAccountingHeadForStoreHouseReceiptDto
             {
                 Id = p.ID,
                 ParentId = p.ParentId,
                 Code = p.Code,
                 Name = p.Name,
                 IsPerson = p.IsPerson,
                 IsNode = !(_accountingHead.Any(x => x.ParentId == p.ID) || p.ParentId == null),//بخش دوم بررسی بخاطر اینکه سرفصل انتخابی جزو حساب های اصلی نباشد
             }).ToList();

        List<ResultGetAllAccountingHeadForStoreHouseReceiptDto> lstAllBaseInfoes = new List<ResultGetAllAccountingHeadForStoreHouseReceiptDto>();
        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return new ResultDto<List<ResultGetAllAccountingHeadForStoreHouseReceiptDto>>()
        {
            Data = lstAccountingHead,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}