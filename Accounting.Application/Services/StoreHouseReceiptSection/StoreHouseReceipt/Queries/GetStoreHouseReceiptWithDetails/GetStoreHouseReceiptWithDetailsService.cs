using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithDetails;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.StoreHouseReceipt;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithDetails;

public class GetStoreHouseReceiptWithDetailsService(IDataBaseContext context) : IGetStoreHouseReceiptWithDetailsService
{
    private readonly IDataBaseContext _context = context;

    private List<AccountingHeadForGetSHRWithDetailsDto> GetlstAccountingHeadForStoreHouseReceipt(Guid StoreHouseReceiptId)
    {
        List<clsAccountingHeadStoreHouseReceipt> AccountingHeadForStoreHouseReceipt = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StoreHouseReceiptId).ToList();
        List<clsAccountingHeadDefaultForReciepts> AccountingHeadDefaultForReciept = _context.AccountingHeadDefaultForRecieptses.Where(x => x.IsActive == true).ToList();
        List<AccountingHeadForGetSHRWithDetailsDto> lst = new List<AccountingHeadForGetSHRWithDetailsDto>();
        foreach (var item in AccountingHeadDefaultForReciept)
        {
            bool blnCheck = true;
            AccountingHeadForGetSHRWithDetailsDto Ah = new AccountingHeadForGetSHRWithDetailsDto
            {
                QuestionSettingName = item.QuestionSetting != null ? item.QuestionSetting.ObjectShowTypeName : "",
            };
            foreach (var item1 in AccountingHeadForStoreHouseReceipt)
            {
                if (item.QuestionSettingId == item1.QuestionSettingId)
                {
                    Ah.AccountingHeadName = item1.AccountingHead != null ? item1.AccountingHead.Name : "";
                    blnCheck = false;
                    break;
                }
            }
            if (blnCheck)
            {
                Ah.AccountingHeadName = item.AccountingHead != null ? item.AccountingHead.Name : "";
            }
            lst.Add(Ah);
        }
        return lst;
    }

    public ResultDto<ResultStoreHouseReceiptWithDetailsDto> GetStoreHouseReceiptWithDetails(RequestStoreHouseReceiptWithDetailsDto Request)
    {
        var qryStoreHouseReceipt = _context.StoreHouseReceipts
            .Where(x => x.ID == Request.StoreHouseReceiptId)
            .Select(p => new ResultStoreHouseReceiptWithDetailsDto()
            {
                Code = p.Code,
                StoreHouseReceiptDate = p.StoreHouseReceiptDate,
                SupplierFactorCode = p.SupplierFactorCode,
                ReceiptDate = p.ReceiptDate,
                StoreHouseReceiptTypeName = p.StoreHouseReceiptType != null ? p.StoreHouseReceiptType.Name : "",
                UserFullName = p.UserInfo != null ? p.UserInfo.FirstName + " " + p.UserInfo.LastName : "",
                OffOnStoreHouseReceipt = p.OffOnStoreHouseReceipt,
                OffOnStoreHouseReceiptInBaseCurrency = p.OffOnStoreHouseReceiptInBaseCurrency,
                OffOnStoreHouseReceiptTypeName = p.OffOnStoreHouseReceiptType != null ? p.OffOnStoreHouseReceiptType.Name : "",
                CarryPriceTypeName = p.carryPriceType != null ? p.carryPriceType.Name : "",
                CarryPrice = p.CarryPrice,
                CarryPriceInBaseCurrency = p.CarryPriceInBaseCurrency,
                StoreHouseReceiptPayingTypeName = p.StoreHouseReceiptPayingType != null ? p.StoreHouseReceiptPayingType.Name : "",
                OtherCurrencyTypeName = p.StoreHouseReceiptOtherCurrencies == null ? "" :
                    p.StoreHouseReceiptOtherCurrencies.First().CurrencyType.Name,
                PayingTypeName = p.StoreHouseReceiptPayingType != null ? p.StoreHouseReceiptPayingType.Name : "",
                lstSHRDocs = p.StoreHouseReceiptDocsMedias.Select(SHRD => new StorehouseReceiptDocsForGetSHRWithDetailsDto
                {
                    Description = SHRD.Media == null ? "" : SHRD.Media.Description != null ? SHRD.Media.Description : "",
                    DocDate = SHRD.DocDate,
                    DocName = SHRD.DocName,
                    DocNum = SHRD.DocNum,
                    MediaId = SHRD.Media == null ? new Guid() : SHRD.Media.ID,
                    MediaTypeName = SHRD.Media == null ? "" : SHRD.Media.MediaType.Name,
                    FileName = SHRD.Media == null ? "" : SHRD.Media.FileName,
                    FilePath = SHRD.Media == null ? "" : SHRD.Media.FilePath
                }).ToList(),
                lstPayingTypeMix = p.StoreHouseReceiptPayingTypeMixeds == null ? null : p.StoreHouseReceiptPayingTypeMixeds.Select(PT => new PayingTypeMixedForGetSHRWithDetailsDto
                {
                    PayingTypeName = p.StoreHouseReceiptPayingType != null ? p.StoreHouseReceiptPayingType.Name : "",
                    lstSHRDocs = PT.StoreHouseReceiptPayingTypeMixedDocsMedias.Select(SHRPTMD => new PayingTypeMixedStorehouseReceiptDocsForGetSHRWithDetailsDto
                    {
                        Description = SHRPTMD.Media == null ? "" : SHRPTMD.Media.Description != null ? SHRPTMD.Media.Description : "",
                        DocDate = SHRPTMD.DocDate,
                        DocName = SHRPTMD.DocName,
                        DocNum = SHRPTMD.DocNum,
                        MediaId = SHRPTMD.Media == null ? new Guid() : SHRPTMD.Media.ID,
                        MediaTypeName = SHRPTMD.Media == null ? "" : SHRPTMD.Media.MediaType.Name,
                        FileName = SHRPTMD.Media == null ? "" : SHRPTMD.Media.FileName,
                        FilePath = SHRPTMD.Media == null ? "" : SHRPTMD.Media.FilePath
                    }).ToList(),
                    ValuePrice = PT.ValuePrice,
                    ValuePriceInBaseCurrency = PT.ValuePriceInBaseCurrency,
                    lstAHSHRPM = PT.AccountingHeadStoreHouseReceiptPayingTypeMixeds.Select(AHSHRPTM => new AccountingHeadStoreHouseReceiptPayingTypeMixedForGetSHRWithDetailsDto
                    {
                        AccountingHeadName = AHSHRPTM.AccountingHead != null ? AHSHRPTM.AccountingHead.Name : "",
                        QuestionSettingName = AHSHRPTM.QuestionSetting != null ? AHSHRPTM.QuestionSetting.ObjectShowTypeName : "",
                    }).ToList(),
                    lstPayingTypeMixChequePaper = PT.StoreHouseReceiptPayingTypeMixedChequePapers.Select(SHRPTMCP => new InsertPayingTypeMixedChequePaperForGetSHRWithDetailsDto
                    {
                        ChequePaper = SHRPTMCP.ChequePaper != null ? SHRPTMCP.ChequePaper : null,
                        DueDate = SHRPTMCP.DueDate,
                        IsChequeOfDay = SHRPTMCP.IsChequeOfDay,
                        IssuanceDate = SHRPTMCP.IssuanceDate,
                        Value = SHRPTMCP.Value,
                        ValueInBaseCurrency = SHRPTMCP.ValueInBaseCurrency
                    }).ToList()
                }).ToList(),
                lstAccountingHeadForStoreHouseReceipt = GetlstAccountingHeadForStoreHouseReceipt(p.ID)
            }).AsQueryable();
        if (qryStoreHouseReceipt.Count() != 0)
        {
            string strMessage = ConstantKeys.RecordFound; //"The record found";
            ResultStoreHouseReceiptWithDetailsDto? ResultStoreHouseReceipt = qryStoreHouseReceipt.FirstOrDefault();
            return new ResultDto<ResultStoreHouseReceiptWithDetailsDto>()
            {
                Data = ResultStoreHouseReceipt,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound; //"The record was not found";
            return new ResultDto<ResultStoreHouseReceiptWithDetailsDto>()
            {
                Data = new ResultStoreHouseReceiptWithDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}