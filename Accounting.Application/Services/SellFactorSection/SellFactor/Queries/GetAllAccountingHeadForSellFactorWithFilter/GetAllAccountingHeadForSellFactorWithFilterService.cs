using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactorWithFilter;
using Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDocByFilter;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Setting;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactorWithFilter;

public class GetAllAccountingHeadForSellFactorWithFilterService(IDataBaseContext context) : IGetAllAccountingHeadForSellFactorWithFilterService
{
    private readonly IDataBaseContext _context = context;
    private readonly List<clsAccountingHead> _accountingHead = context.AccountingHeads.ToList();

    private List<ResultGetAllAccountingHeadForSellFactorWithFilterDto> GetAllChild(List<ResultGetAllAccountingHeadForSellFactorWithFilterDto> lstAH, Guid? Id)
    {
        List<ResultGetAllAccountingHeadForSellFactorWithFilterDto> lstAccountingHead = _accountingHead
            .Select(x => new ResultGetAllAccountingHeadForSellFactorWithFilterDto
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

    public ResultDto<List<ResultGetAllAccountingHeadForSellFactorWithFilterDto>> GetAllAccountingHeadForSellFactorWithFilter(RequestGetAllAccountingHeadForSellFactorWithFilterDto request)
    {
        int rowsCount = 0;
        List<ResultGetAllAccountingHeadForSellFactorWithFilterDto> lstAccountingHead = new List<ResultGetAllAccountingHeadForSellFactorWithFilterDto>();
        if (request.Abbreviation != null)
        {
            clsAccountingHeadDefaultForReciepts? AccountingHeadDefaultForReciepts = _context.AccountingHeadDefaultForRecieptses.Include(x => x.QuestionSetting).FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == request.Abbreviation.ToUpper());
            if (AccountingHeadDefaultForReciepts != null)
            {
                ResultGetAllAccountingHeadForSellFactorWithFilterDto currentAH = _accountingHead.Select(x => new ResultGetAllAccountingHeadForSellFactorWithFilterDto
                {
                    Id = x.ID,
                    Code = x.Code,
                    Name = x.Name,
                    ParentId = x.ParentId
                }).Single(x => x.Id == AccountingHeadDefaultForReciepts.AccountingHeadId);

                bool bln = _accountingHead.Any(x => x.ParentId == currentAH.Id);
                if (bln)
                    currentAH.IsNode = false;
                else
                    currentAH.IsNode = true;
                List<ResultGetAllAccountingHeadForSellFactorWithFilterDto> lstAH = new List<ResultGetAllAccountingHeadForSellFactorWithFilterDto>();
                lstAH.Add(currentAH);
                if (bln)
                    lstAH = GetAllChild(lstAH, currentAH.Id);

                lstAccountingHead = lstAH;
            }
            else
            {
                lstAccountingHead = _accountingHead
                     .Select(p => new ResultGetAllAccountingHeadForSellFactorWithFilterDto
                     {
                         Id = p.ID,
                         ParentId = p.ParentId,
                         Code = p.Code,
                         Name = p.Name,
                         IsPerson = p.IsPerson,
                         IsNode = !(_accountingHead.Any(x => x.ParentId == p.ID) || p.ParentId == null),//بخش دوم بررسی بخاطر اینکه سرفصل انتخابی جزو حساب های اصلی نباشد
                     }).ToList();
            }
        }
        else
        {
            lstAccountingHead = _accountingHead
                 .Select(p => new ResultGetAllAccountingHeadForSellFactorWithFilterDto
                 {
                     Id = p.ID,
                     ParentId = p.ParentId,
                     Code = p.Code,
                     Name = p.Name,
                     IsPerson = p.IsPerson,
                     IsNode = !(_accountingHead.Any(x => x.ParentId == p.ID) || p.ParentId == null),//بخش دوم بررسی بخاطر اینکه سرفصل انتخابی جزو حساب های اصلی نباشد
                 }).ToList();
        }

        string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
        return new ResultDto<List<ResultGetAllAccountingHeadForSellFactorWithFilterDto>>()
        {
            Data = lstAccountingHead,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}