using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactor;
using Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDocByFilter;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Setting;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactor;

public class GetAllAccountingHeadForSellFactorService(IDataBaseContext context) : IGetAllAccountingHeadForSellFactorService
{
    private readonly IDataBaseContext _context = context;
    private readonly List<clsAccountingHead> _accountingHead = context.AccountingHeads.ToList();

    private List<ResultGetAllAccountingHeadForSellFactorDto> GetAllChild(List<ResultGetAllAccountingHeadForSellFactorDto> lstAH, Guid? Id)
    {
        List<ResultGetAllAccountingHeadForSellFactorDto> lstAccountingHead = _accountingHead
            .Select(x => new ResultGetAllAccountingHeadForSellFactorDto
            {
                Id = x.ID,
                Name = x.Name,
                Code = x.Code,
                ParentId = x.ParentId
            }).Where(x => x.ParentId == Id).ToList();
        if (lstAccountingHead.Count != 0)
        {
            foreach (var item in lstAccountingHead)
            {
                bool bln = _accountingHead.Any(x => x.ParentId == item.Id);
                if (bln)
                {
                    item.IsNode = false;
                    lstAH.Add(item);
                    GetAllChild(lstAH, item.Id);
                }
                else
                {
                    item.IsNode = true;
                    lstAH.Add(item);
                }
            }
        }
        return lstAH;
    }

    public ResultDto<List<ResultGetAllAccountingHeadForSellFactorDto>> GetAllAccountingHeadForSellFactor()
    {
        int rowsCount = 0;
        List<ResultGetAllAccountingHeadForSellFactorDto> lstAccountingHead = new List<ResultGetAllAccountingHeadForSellFactorDto>();
        lstAccountingHead = _accountingHead
             .Select(p => new ResultGetAllAccountingHeadForSellFactorDto
             {
                 Id = p.ID,
                 ParentId = p.ParentId,
                 Code = p.Code,
                 Name = p.Name,
                 IsPerson = p.IsPerson,
                 IsNode = !(_accountingHead.Any(x => x.ParentId == p.ID) || p.ParentId == null),//بخش دوم بررسی بخاطر اینکه سرفصل انتخابی جزو حساب های اصلی نباشد
             }).ToList();

        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return new ResultDto<List<ResultGetAllAccountingHeadForSellFactorDto>>()
        {
            Data = lstAccountingHead,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}