using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAccountingHeadDefaultForStoreHouseReceipt;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAccountingHeadDefaultForStoreHouseReceipt;



public class GetAccountingHeadDefaultForStoreHouseReceiptService(IDataBaseContext context) : IGetAccountingHeadDefaultForStoreHouseReceiptService
{
    private readonly IDataBaseContext _context = context;
    public ResultDto<List<ResultGetAccountingHeadDefaultForStoreHouseReceiptDto>> GetAccountingHeadDefaultForStoreHouseReceipt()
    {
        List<ResultGetAccountingHeadDefaultForStoreHouseReceiptDto> lstAccountingHeadDefault =
            _context.AccountingHeadDefaultForRecieptses.Include(x => x.AccountingHead)
            .Where(x => x.IsActive == true && x.QuestionSetting.Question.Contains("StorehouseReciept"))
            .Select(p => new ResultGetAccountingHeadDefaultForStoreHouseReceiptDto
            {
                AccountingHeadId = p.AccountingHeadId,
                QuestionSettingId = p.QuestionSettingId,
                QuestionSetting = p.QuestionSetting.Question,
                Abbreviation = p.QuestionSetting.Abbreviation,
                IsActive = p.IsActive,
                IsPerson = p.AccountingHead.IsPerson
            }).ToList();

        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return new ResultDto<List<ResultGetAccountingHeadDefaultForStoreHouseReceiptDto>>()
        {
            Data = lstAccountingHeadDefault,
            IsSuccess = true,
            Message = strMessage,
            ListCount = lstAccountingHeadDefault.Count
        };
    }
}