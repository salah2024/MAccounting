using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.DocumentDetails.Queries.GetAllDocumentDetails;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Accounting.Domain.Entities.Cost;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllDocumentDetails;

public class GetAllDocumentDetailsService(IDataBaseContext context) : IGetAllDocumentDetailsService
{
    private readonly IDataBaseContext _context = context;
    private List<AllAccountingHeadForDDDto> AllAccountingHead = context.AccountingHeads.Select(item => new AllAccountingHeadForDDDto
    {
        Id = item.ID,
        ParentId = item.ParentId,
        Name = item.Name,
        Code = item.Code
    }).ToList();

    private List<string> getCostCenterParentNameRecursive(List<string> lstParentsName, clsCostCenter CostCenter)
    {
        if (CostCenter.ParentId != null)
        {
            lstParentsName.Add(CostCenter.Name);
            CostCenter = _context.CostCenters.FirstOrDefault(x => x.ID == CostCenter.ParentId);
            return getCostCenterParentNameRecursive(lstParentsName, CostCenter);
        }
        else
        {
            lstParentsName.Add(CostCenter.Name);
            return lstParentsName;
        }
    }

    private string getCostCenterParentName(Guid CostCenterId)
    {
        clsCostCenter CostCenter = _context.CostCenters.Where(cc => cc.ID == CostCenterId).FirstOrDefault();
        List<string> lstParentsName = new List<string>();
        List<string> lstParentsNameFill = getCostCenterParentNameRecursive(lstParentsName, CostCenter);
        string strParentsName = "";
        for (int i = lstParentsNameFill.Count - 1; i >= 0; i--)
        {
            if (i != 0)
                strParentsName += lstParentsNameFill[i] + " - ";
            else
                strParentsName += lstParentsNameFill[i];
        }
        return strParentsName;
    }

    private List<AllAccountingHeadForDDDto> GetAllAccountingHeadParent(Guid AccountingHeadId, List<AllAccountingHeadForDDDto> lstAccHNew)
    {
        AllAccountingHeadForDDDto ThisAccH = AllAccountingHead.Single(x => x.Id == AccountingHeadId);
        AllAccountingHeadForDDDto? AccH = AllAccountingHead.FirstOrDefault(x => x.Id == ThisAccH.ParentId);
        if (AccH != null)
        {
            lstAccHNew.Add(AccH);
            GetAllAccountingHeadParent(AccH.Id, lstAccHNew);
        }
        //else
        //{
        //    lstAccHNew.Add(ThisAccH);
        //}
        return lstAccHNew;
    }
    public ResultDto<List<ResultGetAllDocumentDetailsDto>> GetAllDocumentDetails(RequestGetAllDocumentDetailsDto request)
    {
        int rowsCount = 0;
        List<ResultGetAllDocumentDetailsDto> result = _context.DocumentDetailses.OrderBy(x => x.Order)
            .Include(x => x.UserInfo).Include(x => x.AccountingHead)
            .Include(x => x.DocumentDetailsCostCenter).Include(x => x.DocumentDetailsFileMedias)
            .Include(x => x.DocumentDetailsOtherCurrencies).ThenInclude(x => x.CurrencyType)
            .Include(x => x.DocumentDetailsRequiredDetailedValues)
            .Where(c => c.DocumentId == request.DocumentId)
            .AsEnumerable().Select(
                x => new ResultGetAllDocumentDetailsDto()
                {
                    DocumentDetailsId = x.ID,
                    AccountingHeadCode = x.AccountingHead.Code,
                    AccountingHeadName = x.AccountingHead.Name,
                    AccountingHeadId = x.AccountingHead.ID,
                    UserInfoFullName = x.UserInfo != null ? x.UserInfo.FirstName + " " + x.UserInfo.LastName : "-",
                    DebtorAmount = x.DebtorAmount,
                    CreditorAmount = x.CreditorAmount,
                    Description = x.Description,
                    OtherCurrencyTypeName = x.DocumentDetailsOtherCurrencies.FirstOrDefault() != null ? x.DocumentDetailsOtherCurrencies.FirstOrDefault().CurrencyType.Name : "",
                    lstCostCenterItemsName = x.DocumentDetailsCostCenter.Select(item => new CostCenterItemNameForDocumentDetailsListDto
                    {
                        CostCenterItemName = getCostCenterParentName(item.CostCenterId)
                    }).ToList(),
                    Color = x.DocumentDetailsRequiredDetailedValues != null ? x.DocumentDetailsRequiredDetailedValues.Color != null ? x.DocumentDetailsRequiredDetailedValues.Color : "" : "",
                    Properties = x.DocumentDetailsRequiredDetailedValues != null ? x.DocumentDetailsRequiredDetailedValues.Properties != null ? x.DocumentDetailsRequiredDetailedValues.Properties : "" : "",
                    Size = x.DocumentDetailsRequiredDetailedValues != null ? x.DocumentDetailsRequiredDetailedValues.Size != null ? x.DocumentDetailsRequiredDetailedValues.Size : "" : "",
                    Weight = x.DocumentDetailsRequiredDetailedValues != null ? x.DocumentDetailsRequiredDetailedValues.Weight != null ? x.DocumentDetailsRequiredDetailedValues.Weight : "" : "",
                    Storehouse = x.DocumentDetailsRequiredDetailedValues != null ? x.DocumentDetailsRequiredDetailedValues.Storehouse != null ? x.DocumentDetailsRequiredDetailedValues.Storehouse : "" : "",
                    ProductName = x.DocumentDetailsRequiredDetailedValues != null ? x.DocumentDetailsRequiredDetailedValues.ProductName != null ? x.DocumentDetailsRequiredDetailedValues.ProductName : "" : "",
                    ProductModelStockCount = x.DocumentDetailsRequiredDetailedValues != null ? x.DocumentDetailsRequiredDetailedValues.ProductModelStockCount != null ? x.DocumentDetailsRequiredDetailedValues.ProductModelStockCount.Value : 0 : 0,
                    AccountingNumber = x.DocumentDetailsRequiredDetailedValues != null ? x.DocumentDetailsRequiredDetailedValues.AccountingNumber != null ? x.DocumentDetailsRequiredDetailedValues.AccountingNumber : "" : "",
                    //DocumentDetailsRequiredDetailedValue = x.DocumentDetailsRequiredDetailedValues,
                    //lstFiles = x.DocumentDetailsFileses.Select(item => new AllDocumentDetailsFilesDto
                    //{
                    //    DocumentDetailsFilesId = item.ID,
                    //    FileName = item.FileName,
                    //    FileNum = item.FileNum,
                    //    DocNum=item.DocNum,
                    //    DocDate=item.DocDate,
                    //}).ToList()
                }).ToPaged(request.Page, request.PageSize, out rowsCount).ToList();

        foreach (var item in result)
        {
            item.accountingHeadForDD = GetAllAccountingHeadParent(item.AccountingHeadId, new List<AllAccountingHeadForDDDto>());
        }
        return new ResultDto<List<ResultGetAllDocumentDetailsDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",//لیست بدرستی برگشت داده شد
            Data = result,
            ListCount = rowsCount
        };
    }
}