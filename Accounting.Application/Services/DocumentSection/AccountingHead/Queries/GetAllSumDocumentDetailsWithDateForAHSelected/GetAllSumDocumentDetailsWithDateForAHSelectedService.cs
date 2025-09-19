using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllSumDocumentDetailsWithDateForAHSelected;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllSumDocumentDetailsWithDateForAHSelected;



public class GetAllSumDocumentDetailsWithDateForAHSelectedService: IGetAllSumDocumentDetailsWithDateForAHSelectedService
{
    private IDataBaseContext _context;

    public GetAllSumDocumentDetailsWithDateForAHSelectedService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetAllSumDocumentDetailsWithDateForAHSelectedDto> GetAllSumDocumentDetailsWithDateForAHSelected(
        RequestGetAllSumDocumentDetailsWithDateForAHSelectedDto request)
    {
        List<Guid> lstChildAccountingHead = new List<Guid>();
        var resultGetAllChildAccountingHead = getAllChildAccountingHead(request.AccountingHeadId, request.FromDate, request.ToDate, lstChildAccountingHead);
        var resultGetDocumentAccountingHeadInDocumentDetails = getAllDocumentInDocumentDetails(resultGetAllChildAccountingHead);
        return new ResultDto<ResultGetAllSumDocumentDetailsWithDateForAHSelectedDto>()
        {
            IsSuccess = true,
            Message = "true",
            Data = resultGetDocumentAccountingHeadInDocumentDetails
        };
    }


    private ResultGetAllSumDocumentDetailsWithDateForAHSelectedDto getAllDocumentInDocumentDetails(List<Guid> id)
    {
        decimal sumAllCreditor = 0;
        decimal sumAllDebtor = 0;
        foreach (var item in id)
        {
            var getAllDebtorAndCreditor = _context.DocumentDetailses.Where(d => d.AccountingHeadId == item).Select(x => new
            {
                Debtor = x.DebtorAmount,
                Creditor = x.CreditorAmount

            }).AsQueryable();
            decimal sumCreditor = getAllDebtorAndCreditor.Sum(a => a.Creditor);
            sumAllCreditor += sumCreditor;
            decimal sumDebtor = getAllDebtorAndCreditor.Sum(a => a.Debtor);
            sumAllDebtor += sumDebtor;

        }

        return new ResultGetAllSumDocumentDetailsWithDateForAHSelectedDto()
        {
            Creditor = sumAllCreditor,
            Debtor = sumAllDebtor,
            Balance = sumAllCreditor - sumAllDebtor
        };

    }
    public List<Guid> getAllChildAccountingHead(Guid id,DateTime fromDate, DateTime toDate, List<Guid> lstChildAccountingHeads)
    {

        var accountingChild = _context.AccountingHeads.Where(a => a.ParentId == id && a.InsertDateTime >= fromDate && a.InsertDateTime <= toDate).ToList();
        foreach (var item in accountingChild)
        {
            bool isNotNode = _context.AccountingHeads.Any(a => a.ParentId == item.ID);
            if (isNotNode)
            {

                getAllChildAccountingHead(item.ID,fromDate,toDate, lstChildAccountingHeads);
            }
            else
            {
                lstChildAccountingHeads.Add(item.ID);
            }
        }
        return lstChildAccountingHeads;
    }
}