using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.SellFactor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Common.SellFactorReturnAutoDocumenting;

public class SellFactorForSFReturnClass
{
    public Guid ID { get; set; }
    public string Code { get; set; }
    public Guid SellFactorPayingTypeId { get; set; }
    public clsBaseInfo SellFactorPayingType { get; set; }
    public Guid? UserBuyerId { get; set; }
    public Guid? VisitorId { get; set; }
    public clsUserInfo? UserBuyer { get; set; }
    public bool IsCarryPriceByOur { get; set; }
    public clsBaseInfo carryPriceType { get; set; }
    public decimal CarryPrice { get; set; }
    public decimal OffOnSellFactor { get; set; }
    public Guid OffOnSellFactorTypeId { get; set; }
    public clsBaseInfo OffOnSellFactorType { get; set; }
    public string OffOnSellFactorTypeName { get; set; }
    public clsBaseInfo SellFactorType { get; set; }
    public string SellFactorTypeName { get; set; }
    public long? DocumentNumber { get; set; }
    public string? NumOfDoc { get; set; }
    public ICollection<clsProductModelStockSellFactor> ProductModelSellFactors { get; set; }
    public ICollection<clsAccountingHeadSellFactor> AccountingHeadSellFactors { get; set; }
    public ICollection<clsSellFactorPayingTypeMixed> SellFactorPayingTypeMixeds { get; set; }
    //public ICollection<clsStoreHouseReceiptDocsMedia> StoreHouseReceiptDocsMedias { get; set; }
    public ICollection<clsSellFactorOtherCurrency> SellFactorOtherCurrencies { get; set; }
    public ICollection<clsSellFactorChequePaper> SellFactorChequePapers { get; set; }
}
