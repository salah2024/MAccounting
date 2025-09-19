using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllSumDocumentDetailsForAHSelected;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllSumDocumentDetailsForAHSelected;

public class GetAllSumDocumentDetailsForAHSelectedService: IGetAllSumDocumentDetailsForAHSelectedService
{
    private IDataBaseContext _context;

    public GetAllSumDocumentDetailsForAHSelectedService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetAllSumDocumentDetailsForAHSelectedDto> GetAllSumDocumentDetailsForAHSelected(RequestGetAllSumDocumentDetailsForAHSelectedDto request)
    {
        List<Guid> lstChildAccountingHead = new List<Guid>();
        var resultGetAllChildAccountingHead = getAllChildAccountingHead(request.AccountingHeadId, lstChildAccountingHead);
        var resultGetDocumentAccountingHeadInDocumentDetails = getAllDocumentInDocumentDetails(resultGetAllChildAccountingHead);
        return new ResultDto<ResultGetAllSumDocumentDetailsForAHSelectedDto>()
        {
            IsSuccess = true,
            Message = "true",
            Data = resultGetDocumentAccountingHeadInDocumentDetails
        };
    }

    private ResultGetAllSumDocumentDetailsForAHSelectedDto getAllDocumentInDocumentDetails(List<Guid> id)
    {
        decimal sumAllCreditor = 0;
        decimal sumAllDebtor = 0;
        foreach (var item in id)
        {
            var getAllDebtorAndCreditor  = _context.DocumentDetailses.Where(d => d.AccountingHeadId == item).Select(x=>new
            {
                Debtor= x.DebtorAmount,
                Creditor = x.CreditorAmount

            }).AsQueryable();
            decimal sumCreditor = getAllDebtorAndCreditor.Sum(a => a.Creditor);
            sumAllCreditor += sumCreditor;
            decimal sumDebtor = getAllDebtorAndCreditor.Sum(a => a.Debtor);
            sumAllDebtor += sumDebtor;

        }

        return new ResultGetAllSumDocumentDetailsForAHSelectedDto()
        {
            Creditor = sumAllCreditor,
            Debtor = sumAllDebtor,
            Balance = sumAllCreditor - sumAllDebtor
        };

    }

    public List<Guid> getAllChildAccountingHead(Guid id,List<Guid> lstChildAccountingHeads)
    {
           
        var accountingChild = _context.AccountingHeads.Where(a => a.ParentId == id).ToList();
        foreach (var item in accountingChild)
        {
            bool isNotNode = _context.AccountingHeads.Any(a => a.ParentId == item.ID);
            if (isNotNode)
            {
                    
                getAllChildAccountingHead(item.ID, lstChildAccountingHeads);
            }
            else
            {
                lstChildAccountingHeads.Add(item.ID);
            }
        }
        return lstChildAccountingHeads;
    }
}