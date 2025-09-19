namespace Accounting.Application.Services.Store.ProductModelOff.Commands.StoreInsertProductModelOff;

public partial class StoreInsertProductModelOffService
{
    public class RequestInsertProductModelOffDto
    {
        public Guid ProductModelId { get; set; }
        public Guid UnitId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public List<OffsForInsertProductModelOffDto> lstOffs { get; set; }
        public List<GiftsForInsertProductModelOffDto> lstGifts { get; set; }
    }

    public class OffsForInsertProductModelOffDto
    {
        public decimal Value { get; set; }
        public decimal OffValue { get; set; }
        public Guid OffTypeId { get; set; }
    }

    public class GiftsForInsertProductModelOffDto
    {
        public List<GiftValuesForInsertProductModelOff> lstGiftValues { get; set; }
        public decimal Value { get; set; }
        //public Guid UnitId { get; set; }
    }
    public class GiftValuesForInsertProductModelOff
    {
        public decimal Value { get; set; }
        public Guid UnitId { get; set; }
        public Guid ProductModelId { get; set; }
    }
}