namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Forms;

public class InsertNewProductModelStoreHouseReceiptFrm
{
    public Guid StoreHouseReceiptId { get; set; }
    public Guid ProductModelId { get; set; }
    public DateTime? ProductionDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public bool HasTaxAndToll { get; set; }
    public decimal? TaxValue { get; set; }
    public decimal? TollValue { get; set; }
    public Guid? TaxAndTollValueTypeId { get; set; }
    public decimal Off { get; set; }
    public Guid OffTypeId { get; set; }
    public decimal BuyPrice { get; set; }
    public decimal MainSellPrice { get; set; }
    public decimal? CarryPrice { get; set; }
    public string? BN { get; set; }
    public Guid StorehouseId { get; set; }
    public Guid OtherCurrencyId { get; set; }
    public HashSet<InsertNewPMSHRValuesDto>? lstValues { get; set; }
        = new(new InsertNewPMSHRValuesDtoComparer());
    public HashSet<PropertySubPropertyForPMSHRDto>? lstPropertySubProperty { get; set; }
        = new(new PropertySubPropertyForPMSHRDtoComparer());
}

public class InsertNewPMSHRValuesDtoComparer:IEqualityComparer<InsertNewPMSHRValuesDto>
{
    public bool Equals(InsertNewPMSHRValuesDto? x,InsertNewPMSHRValuesDto? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (ReferenceEquals(x, null)) return false;
        if (ReferenceEquals(y, null)) return false;
        if (x.GetType() != y.GetType()) return false;
        return x.UnitId.Equals(y.UnitId);
    }

    public int GetHashCode(InsertNewPMSHRValuesDto obj)
    {
        return HashCode.Combine(obj.UnitId);
    }
}

public class PropertySubPropertyForPMSHRDtoComparer : IEqualityComparer<PropertySubPropertyForPMSHRDto>
{
    public bool Equals(PropertySubPropertyForPMSHRDto? x, PropertySubPropertyForPMSHRDto? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (ReferenceEquals(x, null)) return false;
        if (ReferenceEquals(y, null)) return false;
        if (x.GetType() != y.GetType()) return false;
        return x.PropertyId.Equals(y.PropertyId);
    }

    public int GetHashCode(PropertySubPropertyForPMSHRDto obj)
    {
        return HashCode.Combine(obj.PropertyId);
    }
}
